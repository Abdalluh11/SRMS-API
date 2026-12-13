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
            select new { id = size.Id, name = (product.Name ?? "") + " - " + size.SizeName }
        ).ToListAsync(cancellationToken);
        return Ok(new { succeeded = true, data = new { employees, productSizes } });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EmployeeMealRequest request, CancellationToken cancellationToken)
    {
        if (!IsValid(request, out var error)) return BadRequest(new { succeeded = false, message = error });
        if (!await ReferencesExist(request.EmployeeId, request.ProductSizeId, cancellationToken))
            return BadRequest(new { succeeded = false, message = "الموظف أو الصنف المحدد غير موجود." });

        var entity = new EmployeeMeal
        {
            EmployeeId = request.EmployeeId,
            ProductSizeId = request.ProductSizeId,
            Quantity = request.Quantity,
            CostValue = request.CostValue,
            DateMeal = request.DateMeal
        };
        context.EmployeeMeals.Add(entity);
        await context.SaveChangesAsync(cancellationToken);
        return Ok(new { succeeded = true, data = entity.Id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] EmployeeMealRequest request, CancellationToken cancellationToken)
    {
        if (!IsValid(request, out var error)) return BadRequest(new { succeeded = false, message = error });
        var entity = await context.EmployeeMeals.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null) return NotFound(new { succeeded = false, message = "سجل الوجبة غير موجود." });
        if (!await ReferencesExist(request.EmployeeId, request.ProductSizeId, cancellationToken))
            return BadRequest(new { succeeded = false, message = "الموظف أو الصنف المحدد غير موجود." });

        entity.EmployeeId = request.EmployeeId;
        entity.ProductSizeId = request.ProductSizeId;
        entity.Quantity = request.Quantity;
        entity.CostValue = request.CostValue;
        entity.DateMeal = request.DateMeal;
        entity.UpdatedAt = DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
        return Ok(new { succeeded = true, data = entity.Id });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var entity = await context.EmployeeMeals.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null) return NotFound(new { succeeded = false, message = "سجل الوجبة غير موجود." });
        entity.IsDeleted = true;
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = User.Identity?.Name ?? "System";
        await context.SaveChangesAsync(cancellationToken);
        return Ok(new { succeeded = true, data = id });
    }

    private async Task<bool> ReferencesExist(int employeeId, int productSizeId, CancellationToken cancellationToken) =>
        await context.Employees.AnyAsync(x => x.Id == employeeId, cancellationToken) &&
        await context.ProductSizes.AnyAsync(x => x.Id == productSizeId, cancellationToken);

    private static bool IsValid(EmployeeMealRequest request, out string error)
    {
        if (request.EmployeeId <= 0 || request.ProductSizeId <= 0 || request.Quantity is null or <= 0 ||
            request.CostValue is < 0 || request.DateMeal is null)
        {
            error = "يرجى اختيار الموظف والصنف والتاريخ وإدخال كمية موجبة وتكلفة غير سالبة.";
            return false;
        }
        error = string.Empty;
        return true;
    }
}

public sealed record EmployeeMealRequest(int EmployeeId, int ProductSizeId, int? Quantity, decimal? CostValue, DateTime? DateMeal);
public sealed record EmployeeMealResponse(int Id, int EmployeeId, string EmployeeName, int ProductSizeId, string ProductName, int? Quantity, decimal? CostValue, DateTime? DateMeal);
