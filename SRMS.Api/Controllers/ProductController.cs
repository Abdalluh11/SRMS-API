using MediatR;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SRMS.Api.Base;
using SRMS.Api.HelperController;
using SRMS.Core.Features.ProductCore.Commands.Models;
using SRMS.Core.Features.ProductCore.Queries.Models;
using SRMS.Core.Features.UnitMeasure.Quaries.Models;
using SRMS.Data.Commons;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Context;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace SRMS.Controllers
{
    

    [ApiController]
    public class ProductsController : AppControllerBase
    {
        private readonly SRMSDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly IImageClass _imageClass;
        public ProductsController(SRMSDbContext context,
                                  IWebHostEnvironment environment,
                                  IImageClass imageClass)
        {
            _imageClass = imageClass;
            _context = context;
            _environment = environment;
        }

        //// GET: api/Products
        //[HttpGet("/products/GetProducts")]
        //public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        //{
        //    return await _context.Products.Include(p => p.ProductSizes).ToListAsync();

        //}





        [HttpGet("/Products/pagination")]
        public async Task<IActionResult> GetProductPagination(
           [FromQuery] GetProductPaginationQuery query)
        {
            var result = await Mediator.Send(query);
            return Ok(result);
        }


        // GET: api/Products/5
        [HttpGet("/products/{id}")]
        public async Task<ActionResult<Product>> GetProduct([FromRoute] int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();
            return product;
        }

        // POST: api/Products
        [HttpPost("/products")]
        public async Task<ActionResult<Product>> PostProduct([FromForm] ProductCreateDto productDto)
        {
           
            var products = await _context.Products.ToListAsync();
            _context.Products.RemoveRange(products);
            await _context.SaveChangesAsync();

            if (!ModelState.IsValid) return BadRequest(ModelState);

          
            string description = productDto.Description;
            if (!string.IsNullOrEmpty(description))
            {
                
                try
                {
                    description = Encoding.UTF8.GetString(Encoding.GetEncoding("iso-8859-1").GetBytes(description));
                }
                catch
                {
                    
                }
            }

            AddProductCommand product = new AddProductCommand
            {
                Name = productDto.Name,
                Description = description, 
                KitchenDepartmentId = productDto.KitchenDepartmentId,
                ImageUrl = string.Empty
            };

            if (productDto.ImageFile != null && productDto.ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "images");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + productDto.ImageFile.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await productDto.ImageFile.CopyToAsync(fileStream);
                }

                product.ImageUrl = "/images/Products/" + uniqueFileName;
            }

            var response = await Mediator.Send(product);
            return NewResult(response);
           

            //return CreatedAtAction("GetProduct", new { id = product.Id }, product);
        }

        // PUT: api/Products/5
        [HttpPut("/products/{id}")]
        public async Task<IActionResult> PutProduct(int id, Product product)
        {
            if (id != product.Id) return BadRequest();
            _context.Entry(product).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Products/5
        [HttpDelete("/products/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    

      // GET: api/Products/5
        [HttpGet("/products/department/{departmentId}")]
        public async Task<IActionResult> GetProductByDepartment([FromRoute] int departmentId)
        {
            var query = new GetProductByDepartmentQuery(departmentId);
            var result = await Mediator.Send(query);

            return NewResult(result);
        }
   
}
public class ProductCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int KitchenDepartmentId { get; set; }
        public IFormFile ImageFile { get; set; } = null!;
    }
}
