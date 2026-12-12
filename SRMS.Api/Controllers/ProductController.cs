using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SRMS.Api.Base;
using SRMS.Core.Features.ProductCore.Commands.Models;
using SRMS.Core.Features.ProductCore.Queries.Models;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Context;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace SRMS.Controllers
{
    [ApiController]
    public class ProductsController : AppControllerBase
    {
        private const long MaxImageBytes = 5 * 1024 * 1024;
        private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp", ".gif"
        };

        private readonly SRMSDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductsController(SRMSDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet("/Products/pagination")]
        public async Task<IActionResult> GetProductPagination([FromQuery] GetProductPaginationQuery query)
        {
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("/products")]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            return Ok(await _context.Products.AsNoTracking().OrderBy(product => product.Name).ToListAsync());
        }

        [HttpGet("/products/management")]
        public async Task<IActionResult> GetProductsForManagement()
        {
            var products = await _context.Products.AsNoTracking().OrderBy(product => product.Name).ToListAsync();
            var departments = await _context.KitchenDepartments.AsNoTracking().ToDictionaryAsync(department => department.Id, department => department.Name);
            var sizes = await _context.ProductSizes.AsNoTracking().ToListAsync();
            var sizesByProduct = sizes.GroupBy(size => size.ProductId).ToDictionary(group => group.Key, group => group
                .OrderBy(size => size.Id)
                .Select(size => new ProductSizeManagementResponse
                {
                    Id = size.Id,
                    SizeName = size.SizeName,
                    Description = size.Description,
                    QuantityInUnit = size.QuantityInUnit,
                    BasePrice = size.BasePrice ?? 0,
                    CostOfGoods = size.CostOfGoods
                })
                .ToList());

            var data = products.Select(product => new ProductManagementResponse
            {
                Id = product.Id,
                Name = product.Name ?? string.Empty,
                Description = product.Description ?? string.Empty,
                ImageUrl = product.ImageUrl,
                KitchenDepartmentId = product.KitchenDepartmentId,
                KitchenDepartmentName = departments.GetValueOrDefault(product.KitchenDepartmentId, string.Empty),
                Sizes = sizesByProduct.GetValueOrDefault(product.Id, new List<ProductSizeManagementResponse>())
            }).ToList();

            return Ok(new { succeeded = true, data });
        }

        [HttpGet("/products/management/kitchen-departments")]
        public async Task<IActionResult> GetKitchenDepartmentsForProducts()
        {
            var data = await _context.KitchenDepartments.AsNoTracking()
                .OrderBy(department => department.Name)
                .Select(department => new KitchenDepartmentManagementResponse { Id = department.Id, Name = department.Name })
                .ToListAsync();

            return Ok(new { succeeded = true, data });
        }

        [HttpGet("/products/{id:int}")]
        public async Task<ActionResult<Product>> GetProduct([FromRoute] int id)
        {
            var product = await _context.Products.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
            if (product == null) return NotFound();
            return product;
        }

        // Legacy product endpoint retained for existing clients. It deliberately does not delete any existing rows.
        [HttpPost("/products")]
        public async Task<ActionResult<Product>> PostProduct([FromForm] ProductCreateDto productDto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);
            if (!await _context.KitchenDepartments.AnyAsync(department => department.Id == productDto.KitchenDepartmentId))
                return BadRequest(new { succeeded = false, message = "قسم المطبخ المحدد غير موجود." });

            var product = new AddProductCommand
            {
                Name = productDto.Name.Trim(),
                Description = productDto.Description?.Trim() ?? string.Empty,
                KitchenDepartmentId = productDto.KitchenDepartmentId,
                ImageUrl = string.Empty
            };

            if (productDto.ImageFile is { Length: > 0 })
            {
                var imageUrl = await SaveImageAsync(productDto.ImageFile);
                if (imageUrl.ErrorMessage != null)
                    return BadRequest(new { succeeded = false, message = imageUrl.ErrorMessage });
                product.ImageUrl = imageUrl.Url!;
            }

            var response = await Mediator.Send(product);
            return NewResult(response);
        }

        [HttpPut("/products/{id:int}")]
        public async Task<IActionResult> PutProduct([FromRoute] int id, [FromBody] Product product)
        {
            if (id != product.Id) return BadRequest();
            if (!await _context.KitchenDepartments.AnyAsync(department => department.Id == product.KitchenDepartmentId))
                return BadRequest(new { succeeded = false, message = "قسم المطبخ المحدد غير موجود." });

            var existing = await _context.Products.FirstOrDefaultAsync(item => item.Id == id);
            if (existing == null) return NotFound();

            existing.Name = product.Name?.Trim();
            existing.Description = product.Description;
            existing.KitchenDepartmentId = product.KitchenDepartmentId;
            if (!string.IsNullOrWhiteSpace(product.ImageUrl)) existing.ImageUrl = product.ImageUrl;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("/products/management")]
        [RequestSizeLimit(MaxImageBytes + 256 * 1024)]
        public async Task<IActionResult> CreateManagedProduct([FromForm] ProductManagementForm request)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);
            var parsed = ParseSizes(request.SizesJson);
            if (parsed.ErrorMessage != null) return BadRequest(new { succeeded = false, message = parsed.ErrorMessage });
            var validationError = ValidateProductInput(request.Name, request.KitchenDepartmentId, parsed.Sizes!);
            if (validationError != null) return BadRequest(new { succeeded = false, message = validationError });
            if (!await _context.KitchenDepartments.AnyAsync(department => department.Id == request.KitchenDepartmentId))
                return BadRequest(new { succeeded = false, message = "قسم المطبخ المحدد غير موجود." });

            var imageUrl = string.Empty;
            if (request.ImageFile is { Length: > 0 })
            {
                var savedImage = await SaveImageAsync(request.ImageFile);
                if (savedImage.ErrorMessage != null)
                    return BadRequest(new { succeeded = false, message = savedImage.ErrorMessage });
                imageUrl = savedImage.Url!;
            }

            var product = new Product
            {
                Name = request.Name.Trim(),
                Description = request.Description?.Trim() ?? string.Empty,
                KitchenDepartmentId = request.KitchenDepartmentId,
                ImageUrl = imageUrl
            };

            await using var transaction = await _context.Database.BeginTransactionAsync();
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            foreach (var sizeInput in parsed.Sizes!)
            {
                _context.ProductSizes.Add(ToProductSize(sizeInput, product.Id));
            }
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(new { succeeded = true, data = await BuildProductResponseAsync(product.Id) });
        }

        [HttpPut("/products/management/{id:int}")]
        [RequestSizeLimit(MaxImageBytes + 256 * 1024)]
        public async Task<IActionResult> UpdateManagedProduct([FromRoute] int id, [FromForm] ProductManagementForm request)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);
            var existing = await _context.Products.FirstOrDefaultAsync(product => product.Id == id);
            if (existing == null) return NotFound();

            var parsed = ParseSizes(request.SizesJson);
            if (parsed.ErrorMessage != null) return BadRequest(new { succeeded = false, message = parsed.ErrorMessage });
            var validationError = ValidateProductInput(request.Name, request.KitchenDepartmentId, parsed.Sizes!);
            if (validationError != null) return BadRequest(new { succeeded = false, message = validationError });
            if (!await _context.KitchenDepartments.AnyAsync(department => department.Id == request.KitchenDepartmentId))
                return BadRequest(new { succeeded = false, message = "قسم المطبخ المحدد غير موجود." });

            var currentSizes = await _context.ProductSizes.Where(size => size.ProductId == id).ToListAsync();
            var currentIds = currentSizes.Select(size => size.Id).ToHashSet();
            var submittedIds = parsed.Sizes!.Where(size => size.Id.HasValue).Select(size => size.Id!.Value).ToList();
            if (submittedIds.Count != submittedIds.Distinct().Count() || submittedIds.Any(sizeId => !currentIds.Contains(sizeId)))
                return BadRequest(new { succeeded = false, message = "تحتوي الأحجام على معرّف غير صالح أو مكرر." });

            var removedSizes = currentSizes.Where(size => !submittedIds.Contains(size.Id)).ToList();
            var removedIds = removedSizes.Select(size => size.Id).ToList();
            if (removedIds.Count > 0 && await HasSizeHistoryAsync(removedIds))
                return Conflict(new { succeeded = false, message = "لا يمكن حذف حجم مرتبط بطلبات أو عروض أو وجبات موظفين؛ يمكنك تعديل بياناته بدلًا من حذفه." });

            string? imageUrl = null;
            if (request.ImageFile is { Length: > 0 })
            {
                var savedImage = await SaveImageAsync(request.ImageFile);
                if (savedImage.ErrorMessage != null)
                    return BadRequest(new { succeeded = false, message = savedImage.ErrorMessage });
                imageUrl = savedImage.Url!;
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            existing.Name = request.Name.Trim();
            existing.Description = request.Description?.Trim() ?? string.Empty;
            existing.KitchenDepartmentId = request.KitchenDepartmentId;
            if (imageUrl != null) existing.ImageUrl = imageUrl;

            foreach (var removed in removedSizes)
            {
                removed.IsDeleted = true;
                removed.DeletedAt = DateTime.UtcNow;
                removed.DeletedBy = User.Identity?.Name;
            }

            foreach (var sizeInput in parsed.Sizes!)
            {
                if (sizeInput.Id.HasValue)
                {
                    var current = currentSizes.Single(size => size.Id == sizeInput.Id.Value);
                    ApplySize(current, sizeInput);
                }
                else
                {
                    _context.ProductSizes.Add(ToProductSize(sizeInput, id));
                }
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return Ok(new { succeeded = true, data = await BuildProductResponseAsync(id) });
        }

        [HttpDelete("/products/management/{id:int}")]
        public Task<IActionResult> DeleteManagedProduct([FromRoute] int id) => DeleteProductSafelyAsync(id);

        [HttpDelete("/products/{id:int}")]
        public Task<IActionResult> DeleteProduct([FromRoute] int id) => DeleteProductSafelyAsync(id);

        [HttpGet("/products/department/{departmentId:int}")]
        public async Task<IActionResult> GetProductByDepartment([FromRoute] int departmentId)
        {
            var query = new GetProductByDepartmentQuery(departmentId);
            var result = await Mediator.Send(query);
            return NewResult(result);
        }

        private async Task<IActionResult> DeleteProductSafelyAsync(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(item => item.Id == id);
            if (product == null) return NotFound();

            var sizes = await _context.ProductSizes.IgnoreQueryFilters().Where(size => size.ProductId == id).ToListAsync();
            var sizeIds = sizes.Select(size => size.Id).ToList();
            if (await _context.CookingPatches.IgnoreQueryFilters().AnyAsync(patch => patch.ProductId == id) ||
                (sizeIds.Count > 0 && await HasSizeHistoryAsync(sizeIds)))
            {
                return Conflict(new { succeeded = false, message = "لا يمكن حذف هذا المنتج لارتباطه بسجلات تشغيل أو طلبات أو عروض أو وجبات موظفين." });
            }

            foreach (var size in sizes)
            {
                size.IsDeleted = true;
                size.DeletedAt = DateTime.UtcNow;
                size.DeletedBy = User.Identity?.Name;
            }
            product.IsDeleted = true;
            product.DeletedAt = DateTime.UtcNow;
            product.DeletedBy = User.Identity?.Name;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private async Task<bool> HasSizeHistoryAsync(IReadOnlyCollection<int> sizeIds)
        {
            if (sizeIds.Count == 0) return false;
            return await _context.OrderProductsizes.IgnoreQueryFilters().AnyAsync(item => sizeIds.Contains(item.ProductSizeId)) ||
                   await _context.OfferProductSizes.IgnoreQueryFilters().AnyAsync(item => sizeIds.Contains(item.ProductSizeId)) ||
                   await _context.EmployeeMeals.IgnoreQueryFilters().AnyAsync(item => sizeIds.Contains(item.ProductSizeId));
        }

        private async Task<ProductManagementResponse?> BuildProductResponseAsync(int productId)
        {
            var product = await _context.Products.AsNoTracking().FirstOrDefaultAsync(item => item.Id == productId);
            if (product == null) return null;
            var departmentName = await _context.KitchenDepartments.AsNoTracking()
                .Where(department => department.Id == product.KitchenDepartmentId)
                .Select(department => department.Name)
                .FirstOrDefaultAsync() ?? string.Empty;
            var sizes = await _context.ProductSizes.AsNoTracking()
                .Where(size => size.ProductId == productId)
                .OrderBy(size => size.Id)
                .Select(size => new ProductSizeManagementResponse
                {
                    Id = size.Id,
                    SizeName = size.SizeName,
                    Description = size.Description,
                    QuantityInUnit = size.QuantityInUnit,
                    BasePrice = size.BasePrice ?? 0,
                    CostOfGoods = size.CostOfGoods
                })
                .ToListAsync();

            return new ProductManagementResponse
            {
                Id = product.Id,
                Name = product.Name ?? string.Empty,
                Description = product.Description ?? string.Empty,
                ImageUrl = product.ImageUrl,
                KitchenDepartmentId = product.KitchenDepartmentId,
                KitchenDepartmentName = departmentName,
                Sizes = sizes
            };
        }

        private async Task<(string? Url, string? ErrorMessage)> SaveImageAsync(IFormFile image)
        {
            if (image.Length > MaxImageBytes) return (null, "حجم الصورة يجب ألا يتجاوز 5 ميغابايت.");
            var extension = Path.GetExtension(Path.GetFileName(image.FileName));
            if (!AllowedImageExtensions.Contains(extension))
                return (null, "امتداد الصورة غير مدعوم. استخدم JPG أو PNG أو WEBP أو GIF.");

            var webRoot = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
            var imageDirectory = Path.Combine(webRoot, "images", "products");
            Directory.CreateDirectory(imageDirectory);
            var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
            var path = Path.Combine(imageDirectory, fileName);
            await using (var stream = System.IO.File.Create(path))
            {
                await image.CopyToAsync(stream);
            }
            return ($"/images/products/{fileName}", null);
        }

        private static (List<ProductSizeInput>? Sizes, string? ErrorMessage) ParseSizes(string? sizesJson)
        {
            if (string.IsNullOrWhiteSpace(sizesJson)) return (null, "أضف حجمًا واحدًا على الأقل للمنتج.");
            try
            {
                var sizes = JsonSerializer.Deserialize<List<ProductSizeInput>>(sizesJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                return sizes == null ? (null, "بيانات الأحجام غير صالحة.") : (sizes, null);
            }
            catch (JsonException)
            {
                return (null, "تعذر قراءة بيانات الأحجام.");
            }
        }

        private string? ValidateProductInput(string name, int kitchenDepartmentId, IReadOnlyCollection<ProductSizeInput> sizes)
        {
            if (string.IsNullOrWhiteSpace(name)) return "اسم المنتج مطلوب.";
            if (!ModelState.IsValid) return "تحقق من قيم المنتج والأحجام.";
            if (sizes.Count == 0) return "أضف حجمًا واحدًا على الأقل للمنتج.";
            if (sizes.Any(size => string.IsNullOrWhiteSpace(size.SizeName) || size.QuantityInUnit < 1 || size.BasePrice < 0 || size.CostOfGoods < 0 ||
                                  decimal.Truncate(size.BasePrice) != size.BasePrice || decimal.Truncate(size.CostOfGoods) != size.CostOfGoods))
                return "كل حجم يحتاج اسمًا وكمية موجبة وأسعارًا وتكلفة صحيحة لا تقل عن صفر.";
            if (sizes.Select(size => size.SizeName.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() != sizes.Count)
                return "لا يمكن تكرار اسم الحجم داخل المنتج نفسه.";
            return null;
        }

        private static ProductSize ToProductSize(ProductSizeInput input, int productId)
        {
            var size = new ProductSize { ProductId = productId };
            ApplySize(size, input);
            return size;
        }

        private static void ApplySize(ProductSize target, ProductSizeInput input)
        {
            target.SizeName = input.SizeName.Trim();
            target.Description = input.Description?.Trim() ?? string.Empty;
            target.QuantityInUnit = input.QuantityInUnit;
            target.BasePrice = input.BasePrice;
            target.CostOfGoods = input.CostOfGoods;
        }
    }

    public sealed class ProductCreateDto
    {
        [Required, StringLength(255, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        [Range(1, int.MaxValue)]
        public int KitchenDepartmentId { get; set; }
        public IFormFile? ImageFile { get; set; }
    }

    public sealed class ProductManagementForm
    {
        [Required, StringLength(255, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        [Range(1, int.MaxValue)]
        public int KitchenDepartmentId { get; set; }
        public IFormFile? ImageFile { get; set; }
        [Required]
        public string SizesJson { get; set; } = string.Empty;
    }

    public sealed class ProductSizeInput
    {
        public int? Id { get; set; }
        public string SizeName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int QuantityInUnit { get; set; }
        public decimal BasePrice { get; set; }
        public decimal CostOfGoods { get; set; }
    }

    public sealed class ProductManagementResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public int KitchenDepartmentId { get; set; }
        public string KitchenDepartmentName { get; set; } = string.Empty;
        public List<ProductSizeManagementResponse> Sizes { get; set; } = new();
    }

    public sealed class ProductSizeManagementResponse
    {
        public int Id { get; set; }
        public string SizeName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int QuantityInUnit { get; set; }
        public decimal BasePrice { get; set; }
        public decimal CostOfGoods { get; set; }
    }

    public sealed class KitchenDepartmentManagementResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
