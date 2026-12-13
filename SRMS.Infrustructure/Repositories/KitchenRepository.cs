using Microsoft.EntityFrameworkCore;
using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Abstracts;
using SRMS.Infrustructure.Context;
using SRMS.Infrustructure.InfrustructureBases;

namespace SRMS.Infrustructure.Repositories;

public sealed class KitchenRepository : BaseEntityGenericRepositoryAsync<Kitchen>, IKitchenRepository
{
    private readonly SRMSDbContext _context;

    public KitchenRepository(SRMSDbContext dbContext) : base(dbContext)
    {
        _context = dbContext;
    }

    public Task<List<Kitchen>> GetEntityListAsync()
    {
        return _context.Kitchens.ToListAsync();
    }

    public Task<Kitchen?> GetKitchenByUserId(int userId)
    {
        return _context.Kitchens.FirstOrDefaultAsync(kitchen => kitchen.Id == userId);
    }

    public async Task<List<KitchenManagementDto>> GetAllForManagementAsync(CancellationToken cancellationToken)
    {
        return await (
            from kitchen in _context.Kitchens.AsNoTracking()
            join user in _context.UsersApplication.AsNoTracking().Where(item => !item.IsDeleted)
                on kitchen.Id equals user.Id
            join managerUser in _context.UsersApplication.AsNoTracking().Where(item => !item.IsDeleted)
                on kitchen.ManageId equals managerUser.Id into managerUsers
            from managerUser in managerUsers.DefaultIfEmpty()
            join inventory in _context.Inventories.AsNoTracking().Where(item => !item.IsDeleted)
                on kitchen.SubInventoryId equals inventory.Id into inventories
            from inventory in inventories.DefaultIfEmpty()
            where !kitchen.IsDeleted && user.SystemUser == "Kitchen"
            orderby kitchen.Id
            select new KitchenManagementDto
            {
                Id = kitchen.Id,
                Name = user.UserName ?? $"مطبخ #{kitchen.Id}",
                Email = user.Email ?? string.Empty,
                Description = kitchen.Description,
                ManagerId = kitchen.ManageId,
                ManagerName = managerUser == null ? null : managerUser.UserName,
                SubInventoryId = kitchen.SubInventoryId,
                SubInventoryName = inventory == null ? null : inventory.Name,
                IsActive = user.IsActive ?? true
            }).ToListAsync(cancellationToken);
    }

    public async Task<List<KitchenManagerOptionDto>> GetProductionManagerOptionsAsync(CancellationToken cancellationToken)
    {
        return await (
            from manager in _context.ProductionManagers.AsNoTracking()
            join user in _context.UsersApplication.AsNoTracking().Where(item => !item.IsDeleted)
                on manager.Id equals user.Id
            where !manager.IsDeleted && user.SystemUser == "Party"
            orderby user.UserName
            select new KitchenManagerOptionDto
            {
                Id = manager.Id,
                Name = user.UserName ?? $"مدير إنتاج #{manager.Id}",
                IsActive = user.IsActive ?? true
            }).ToListAsync(cancellationToken);
    }

    public Task<bool> IsProductionManagerAsync(int managerId, CancellationToken cancellationToken)
    {
        return (
            from manager in _context.ProductionManagers.AsNoTracking()
            join user in _context.UsersApplication.AsNoTracking()
                on manager.Id equals user.Id
            where manager.Id == managerId
                && !manager.IsDeleted
                && !user.IsDeleted
                && user.SystemUser == "Party"
            select manager.Id).AnyAsync(cancellationToken);
    }

    public Task<bool> HasKitchenDepartmentsAsync(int kitchenId, CancellationToken cancellationToken)
    {
        return _context.KitchenDepartments
            .AnyAsync(department => department.KitchenId == kitchenId, cancellationToken);
    }

    public async Task ArchiveKitchenAndInventoryAsync(Kitchen kitchen, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        kitchen.IsDeleted = true;
        kitchen.DeletedAt = now;
        kitchen.DeletedBy = "System";

        var subInventory = await _context.SubInventories
            .SingleOrDefaultAsync(item => item.Id == kitchen.SubInventoryId, cancellationToken);
        if (subInventory is not null)
        {
            subInventory.IsDeleted = true;
            subInventory.DeletedAt = now;
            subInventory.DeletedBy = "System";
        }

        var inventory = await _context.Inventories
            .SingleOrDefaultAsync(item => item.Id == kitchen.SubInventoryId, cancellationToken);
        if (inventory is not null)
        {
            inventory.IsDeleted = true;
            inventory.DeletedAt = now;
            inventory.DeletedBy = "System";
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
