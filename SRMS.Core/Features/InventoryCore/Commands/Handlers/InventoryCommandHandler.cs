using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.InventoryCore.Commands.Models;
using SRMS.Core.Features.InventoryCore.Queries.Responses;
using SRMS.Core.Resources;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Context;

namespace SRMS.Core.Features.InventoryCore.Commands.Handlers;

public sealed class InventoryCommandHandler : ResponseHandler,
    IRequestHandler<CreateInventoryCommand, Response<GetInventoryResponse>>,
    IRequestHandler<UpdateInventoryCommand, Response<GetInventoryResponse>>,
    IRequestHandler<DeleteInventoryCommand, Response<string>>
{
    private readonly SRMSDbContext _dbContext;

    public InventoryCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        SRMSDbContext dbContext) : base(stringLocalizer)
    {
        _dbContext = dbContext;
    }

    public async Task<Response<GetInventoryResponse>> Handle(
        CreateInventoryCommand request,
        CancellationToken cancellationToken)
    {
        var name = request.Name.Trim();
        var type = request.Type.Trim();
        type = string.Equals(type, "Main", StringComparison.OrdinalIgnoreCase) ? "Main" : "Sub";
        var location = NormalizeLocation(request.Location);

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var account = new Account
        {
            ParentAccountId = null,
            Balance = 0,
            Name = name,
            // موصلات المخازن الحالية تسجل الحساب بهذه القيمة سواء كان المخزن رئيسيًا أو فرعيًا.
            Type = "Sub",
            CreatedBy = "1",
            IsDeleted = false
        };
        _dbContext.Accounts.Add(account);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var inventory = new Inventory
        {
            Name = name,
            Location = location,
            Type = type,
            AccountId = account.Id,
            CreatedBy = "1",
            IsDeleted = false
        };
        _dbContext.Inventories.Add(inventory);
        await _dbContext.SaveChangesAsync(cancellationToken);

        if (type == "Sub")
        {
            _dbContext.SubInventories.Add(new SubInventory
            {
                Id = inventory.Id,
                CreatedBy = "1",
                IsDeleted = false
            });
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);

        var response = ToResponse(inventory);
        return Created(new List<GetInventoryResponse> { response });
    }

    public async Task<Response<GetInventoryResponse>> Handle(
        UpdateInventoryCommand request,
        CancellationToken cancellationToken)
    {
        var inventory = await _dbContext.Inventories
            .SingleOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

        if (inventory is null)
            return NotFound<GetInventoryResponse>("المخزن غير موجود أو محذوف.");

        inventory.Name = request.Name.Trim();
        inventory.Location = NormalizeLocation(request.Location);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Success(new List<GetInventoryResponse> { ToResponse(inventory) });
    }

    public async Task<Response<string>> Handle(
        DeleteInventoryCommand request,
        CancellationToken cancellationToken)
    {
        var inventory = await _dbContext.Inventories
            .SingleOrDefaultAsync(item => item.Id == request.Id, cancellationToken);

        if (inventory is null)
            return NotFound<string>("المخزن غير موجود أو محذوف.");

        if (inventory.Type == "Main" && await _dbContext.MainInventories
                .AnyAsync(item => item.InventoryId == inventory.Id, cancellationToken))
        {
            return BadRequest<string>("لا يمكن حذف المخزن الرئيسي لأنه مرتبط بمستخدم أو مدير مخزون.");
        }

        if (inventory.Type == "Sub")
        {
            var isAssignedToKitchen = await _dbContext.Kitchens
                .AnyAsync(item => item.SubInventoryId == inventory.Id, cancellationToken);
            var isAssignedToKitchenDepartment = await _dbContext.KitchenDepartments
                .AnyAsync(item => item.SubInventoryId == inventory.Id, cancellationToken);

            if (isAssignedToKitchen || isAssignedToKitchenDepartment)
                return BadRequest<string>("لا يمكن حذف المخزن الفرعي لأنه مرتبط بمطبخ أو قسم مطبخ.");
        }

        // أرشفة سجل المخزون والعلاقة الفرعية فقط. تبقى الحسابات والحركات التاريخية محفوظة للتدقيق.
        inventory.IsDeleted = true;
        inventory.DeletedAt = DateTime.UtcNow;
        inventory.DeletedBy = "System";

        if (inventory.Type == "Sub")
        {
            var subInventory = await _dbContext.SubInventories
                .SingleOrDefaultAsync(item => item.Id == inventory.Id, cancellationToken);
            if (subInventory is not null)
            {
                subInventory.IsDeleted = true;
                subInventory.DeletedAt = DateTime.UtcNow;
                subInventory.DeletedBy = "System";
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return Deleted<string>("تم حذف المخزن منطقيًا.");
    }

    private static string? NormalizeLocation(string? location)
    {
        var normalized = location?.Trim();
        return string.IsNullOrEmpty(normalized) ? null : normalized;
    }

    private static GetInventoryResponse ToResponse(Inventory inventory) => new()
    {
        Id = inventory.Id,
        Name = inventory.Name,
        Location = inventory.Location,
        Type = inventory.Type,
        AccountId = inventory.AccountId
    };
}
