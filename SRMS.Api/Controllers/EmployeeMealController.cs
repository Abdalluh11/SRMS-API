using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SRMS.Api.Base;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Context;

namespace SRMS.Api.Controllers;

[ApiController]
[Authorize]
[Route("EmployeeMeal")]
public sealed class EmployeeMealController(SRMSDbContext context) : AppControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var meals = await (
            from meal in context.EmployeeMeals.AsNoTracking()
            join employee in context.Employees.AsNoTracking() on meal.EmployeeId equals employee.Id
            join party in context.Parties.AsNoTracking() on employee.Id equals party.Id
            join size in context.ProductSizes.AsNoTracking() on meal.ProductSizeId equals size.Id
            join product in context.Products.AsNoTracking() on size.ProductId equals product.Id
            orderby meal.DateMeal descending, meal.Id descending
            select new EmployeeMealResponse(meal.Id, meal.EmployeeId,
                (party.FirstName + " " + party.MiddleName + " " + party.LastName).Trim(),
                meal.ProductSizeId, (product.Name ?? "") + " - " + size.SizeName,
                meal.Quantity, meal.CostValue, meal.DateMeal)
        ).ToListAsync(cancellationToken);
        return Ok(new { succeeded = true, data = meals });
    }

    [HttpGet("lookups")]
    public async Task<IActionResult> GetLookups(CancellationToken cancellationToken)
    {
        var employees = await (
            from employee in context.Employees.AsNoTracking()
            join party in context.Parties.AsNoTracking() on employee.Id equals party.Id
            orderby party.FirstName, party.LastName
            select new { id = employee.Id, name = (party.FirstName + " " + party.LastName).Trim() }
        ).ToListAsync(cancellationToken);
        var productSizes = await (
            from size in context.ProductSizes.AsNoTracking()
            join product in context.Products.AsNoTracking() on size.ProductId equals product.Id
            orderby product.Name, size.SizeName
            select new { id = size.Id, name = (product.Name ?? "") + " - " + size.SizeName, costOfGoods = size.CostOfGoods }
        ).ToListAsync(cancellationToken);
        return Ok(new { succeeded = true, data = new { employees, productSizes } });
    }

    // Each selected product size is saved as a separate EmployeeMeal row.
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EmployeeMealBatchRequest request, CancellationToken cancellationToken)
    {
        if (request.EmployeeId <= 0 || request.DateMeal is null || request.Items is not { Length: > 0 } ||
            request.Items.Any(item => item.ProductSizeId <= 0 || item.Quantity <= 0))
            return BadRequest(new { succeeded = false, message = "اختر الموظف والتاريخ وصنفًا واحدًا على الأقل، وأدخل كمية موجبة لكل صنف." });
        if (!await context.Employees.AnyAsync(x => x.Id == request.EmployeeId, cancellationToken))
            return BadRequest(new { succeeded = false, message = "الموظف المحدد غير موجود." });

        var sizes = await LoadSizes(request.Items.Select(item => item.ProductSizeId), cancellationToken);
        if (sizes is null) return BadRequest(new { succeeded = false, message = "أحد أحجام الأصناف المحددة غير موجود." });
        var rows = request.Items.Select(item => new EmployeeMeal
        {
            EmployeeId = request.EmployeeId,
            ProductSizeId = item.ProductSizeId,
            Quantity = item.Quantity,
            CostValue = sizes[item.ProductSizeId].CostOfGoods * item.Quantity,
            DateMeal = request.DateMeal
        }).ToList();
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        context.EmployeeMeals.AddRange(rows);
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Ok(new { succeeded = true, data = rows.Select(row => row.Id), totalCost = rows.Sum(row => row.CostValue ?? 0) });
    }

    [HttpPut("group")]
    public async Task<IActionResult> UpdateGroup([FromBody] EmployeeMealGroupUpdateRequest request, CancellationToken cancellationToken)
    {
        if (request.OriginalEmployeeId <= 0 || request.EmployeeId <= 0 || request.DateMeal is null || request.ExistingIds is not { Length: > 0 } || request.Items is not { Length: > 0 } ||
            request.Items.Any(item => item.ProductSizeId <= 0 || item.Quantity <= 0) ||
            request.Items.Where(item => item.Id.HasValue).Select(item => item.Id!.Value).Distinct().Count() != request.Items.Count(item => item.Id.HasValue))
            return BadRequest(new { succeeded = false, message = "بيانات الوجبة أو الأصناف غير مكتملة." });

        var existingIds = request.ExistingIds.Distinct().ToArray();
        if (existingIds.Length != request.ExistingIds.Length)
            return BadRequest(new { succeeded = false, message = "قائمة سجلات الوجبة غير صحيحة." });
        var currentRows = await context.EmployeeMeals
            .Where(meal => existingIds.Contains(meal.Id))
            .ToListAsync(cancellationToken);
        if (currentRows.Count != existingIds.Length || currentRows.Any(row =>
                row.EmployeeId != request.OriginalEmployeeId || row.DateMeal != request.OriginalDateMeal))
            return BadRequest(new { succeeded = false, message = "تغيرت بيانات الوجبة؛ أعد تحميل الصفحة ثم حاول مجددًا." });
        if (request.Items.Any(item => item.Id.HasValue && !existingIds.Contains(item.Id.Value)))
            return BadRequest(new { succeeded = false, message = "أحد أصناف التعديل لا ينتمي إلى هذه الوجبة." });
        if (!await context.Employees.AnyAsync(employee => employee.Id == request.EmployeeId, cancellationToken))
            return BadRequest(new { succeeded = false, message = "الموظف المحدد غير موجود." });

        var sizes = await LoadSizes(request.Items.Select(item => item.ProductSizeId), cancellationToken);
        if (sizes is null) return BadRequest(new { succeeded = false, message = "أحد أحجام الأصناف المحددة غير موجود." });
        var rowsById = currentRows.ToDictionary(row => row.Id);
        var retainedIds = request.Items.Where(item => item.Id.HasValue).Select(item => item.Id!.Value).ToHashSet();
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        foreach (var item in request.Items)
        {
            if (item.Id is int id)
            {
                var row = rowsById[id];
                row.EmployeeId = request.EmployeeId;
                row.ProductSizeId = item.ProductSizeId;
                row.Quantity = item.Quantity;
                row.CostValue = sizes[item.ProductSizeId].CostOfGoods * item.Quantity;
                row.DateMeal = request.DateMeal;
                row.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                context.EmployeeMeals.Add(new EmployeeMeal
                {
                    EmployeeId = request.EmployeeId,
                    ProductSizeId = item.ProductSizeId,
                    Quantity = item.Quantity,
                    CostValue = sizes[item.ProductSizeId].CostOfGoods * item.Quantity,
                    DateMeal = request.DateMeal
                });
            }
        }
        foreach (var removed in currentRows.Where(row => !retainedIds.Contains(row.Id))) MarkDeleted(removed);
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Ok(new { succeeded = true, data = true });
    }

    [HttpDelete("group")]
    public async Task<IActionResult> DeleteGroup([FromBody] EmployeeMealGroupDeleteRequest request, CancellationToken cancellationToken)
    {
        if (request.EmployeeId <= 0 || request.MealIds is not { Length: > 0 })
            return BadRequest(new { succeeded = false, message = "بيانات الوجبة المراد حذفها غير مكتملة." });
        var ids = request.MealIds.Distinct().ToArray();
        if (ids.Length != request.MealIds.Length)
            return BadRequest(new { succeeded = false, message = "قائمة أصناف الوجبة غير صحيحة." });
        var rows = await context.EmployeeMeals.Where(meal => ids.Contains(meal.Id)).ToListAsync(cancellationToken);
        if (rows.Count != ids.Length || rows.Any(row => row.EmployeeId != request.EmployeeId || row.DateMeal != request.DateMeal))
            return BadRequest(new { succeeded = false, message = "تغيرت بيانات الوجبة؛ أعد تحميل الصفحة ثم حاول مجددًا." });
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        foreach (var row in rows) MarkDeleted(row);
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Ok(new { succeeded = true, data = ids.Length });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] EmployeeMealItemUpdateRequest request, CancellationToken cancellationToken)
    {
        if (request.EmployeeId <= 0 || request.ProductSizeId <= 0 || request.Quantity <= 0 || request.DateMeal is null)
            return BadRequest(new { succeeded = false, message = "اختر الموظف والصنف والتاريخ وأدخل كمية موجبة." });
        var entity = await context.EmployeeMeals.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null) return NotFound(new { succeeded = false, message = "سجل الصنف غير موجود." });
        var size = await context.ProductSizes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.ProductSizeId, cancellationToken);
        if (size is null || !await context.Employees.AnyAsync(x => x.Id == request.EmployeeId, cancellationToken))
            return BadRequest(new { succeeded = false, message = "الموظف أو حجم الصنف المحدد غير موجود." });
        entity.EmployeeId = request.EmployeeId;
        entity.ProductSizeId = request.ProductSizeId;
        entity.Quantity = request.Quantity;
        entity.CostValue = size.CostOfGoods * request.Quantity;
        entity.DateMeal = request.DateMeal;
        entity.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
        return Ok(new { succeeded = true, data = entity.Id, costValue = entity.CostValue });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var entity = await context.EmployeeMeals.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null) return NotFound(new { succeeded = false, message = "سجل الصنف غير موجود." });
        MarkDeleted(entity);
        await context.SaveChangesAsync(cancellationToken);
        return Ok(new { succeeded = true, data = id });
    }

    private async Task<Dictionary<int, ProductSize>?> LoadSizes(IEnumerable<int> productSizeIds, CancellationToken cancellationToken)
    {
        var ids = productSizeIds.Distinct().ToArray();
        var sizes = await context.ProductSizes.AsNoTracking().Where(size => ids.Contains(size.Id))
            .ToDictionaryAsync(size => size.Id, cancellationToken);
        return sizes.Count == ids.Length ? sizes : null;
    }

    private void MarkDeleted(EmployeeMeal row)
    {
        row.IsDeleted = true;
        row.DeletedAt = DateTime.UtcNow;
        row.DeletedBy = User.Identity?.Name ?? "System";
    }
}

public sealed record EmployeeMealBatchRequest(int EmployeeId, DateTime? DateMeal, EmployeeMealItemRequest[]? Items);
public sealed record EmployeeMealItemRequest(int ProductSizeId, int Quantity);
public sealed record EmployeeMealItemUpdateRequest(int EmployeeId, int ProductSizeId, int Quantity, DateTime? DateMeal);
public sealed record EmployeeMealGroupLineRequest(int? Id, int ProductSizeId, int Quantity);
public sealed record EmployeeMealGroupUpdateRequest(int OriginalEmployeeId, DateTime? OriginalDateMeal, int EmployeeId, DateTime? DateMeal, int[]? ExistingIds, EmployeeMealGroupLineRequest[]? Items);
public sealed record EmployeeMealGroupDeleteRequest(int EmployeeId, DateTime? DateMeal, int[]? MealIds);
public sealed record EmployeeMealResponse(int Id, int EmployeeId, string EmployeeName, int ProductSizeId, string ProductName, int? Quantity, decimal? CostValue, DateTime? DateMeal);
