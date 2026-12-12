using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SRMS.Api.Base;
using SRMS.Core.Features.ApplicationUser.Commands.Models;
using SRMS.Data.Entities.Identity;
using SRMS.Infrustructure.Context;

namespace SRMS.Api.Controllers;

[ApiController]
public sealed class KitchenController : AppControllerBase
{
    private readonly SRMSDbContext _dbContext;
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;

    public KitchenController(
        SRMSDbContext dbContext,
        UserManager<User> userManager,
        RoleManager<Role> roleManager)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    [HttpGet("/Kitchen")]
    public async Task<IActionResult> GetAllKitchen(CancellationToken cancellationToken)
    {
        var kitchens = await (
            from kitchen in _dbContext.Kitchens.AsNoTracking()
            join user in _dbContext.UsersApplication.AsNoTracking().Where(item => !item.IsDeleted)
                on kitchen.Id equals user.Id
            join managerUser in _dbContext.UsersApplication.AsNoTracking().Where(item => !item.IsDeleted)
                on kitchen.ManageId equals managerUser.Id into managerUsers
            from managerUser in managerUsers.DefaultIfEmpty()
            join inventory in _dbContext.Inventories.AsNoTracking()
                on kitchen.SubInventoryId equals inventory.Id into inventories
            from inventory in inventories.DefaultIfEmpty()
            where user.SystemUser == "Kitchen"
            orderby kitchen.Id
            select new KitchenListItem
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

        return Ok(new { Succeeded = true, Data = kitchens });
    }

    [HttpGet("/Kitchen/Options")]
    public async Task<IActionResult> GetKitchenOptions(CancellationToken cancellationToken)
    {
        var managers = await (
            from manager in _dbContext.ProductionManagers.AsNoTracking()
            join user in _dbContext.UsersApplication.AsNoTracking().Where(item => !item.IsDeleted)
                on manager.Id equals user.Id
            where user.SystemUser == "Party"
            orderby user.UserName
            select new KitchenManagerOption
            {
                Id = manager.Id,
                Name = user.UserName ?? $"مدير إنتاج #{manager.Id}",
                IsActive = user.IsActive ?? true
            }).ToListAsync(cancellationToken);

        var kitchenRole = await _roleManager.FindByNameAsync("Kitchen");
        return Ok(new
        {
            Succeeded = true,
            Data = new KitchenOptions
            {
                KitchenRoleId = kitchenRole?.Id,
                Managers = managers
            }
        });
    }

    [HttpPost("/Kitchen")]
    public async Task<IActionResult> CreateKitchen(
        [FromBody] CreateKitchenRequest request,
        CancellationToken cancellationToken)
    {
        if (!await IsValidManagerAsync(request.ManagerId, cancellationToken))
            return BadRequest(new { Succeeded = false, Message = "اختر مدير إنتاج موجودًا في النظام." });

        var kitchenRole = await _roleManager.FindByNameAsync("Kitchen");
        if (kitchenRole is null)
            return BadRequest(new { Succeeded = false, Message = "دور Kitchen غير مهيأ في النظام." });

        var command = new AddUserCommand
        {
            UserName = request.Name.Trim(),
            Email = request.Email.Trim(),
            Password = request.Password,
            ConfirmPassword = request.ConfirmPassword,
            UserType = "Kitchen",
            roleId = kitchenRole.Id,
            ManageId = request.ManagerId,
            Description = NormalizeDescription(request.Description)
        };

        var result = await Mediator.Send(command, cancellationToken);
        return NewResult(result);
    }

    [HttpPut("/Kitchen/{id:int}")]
    public async Task<IActionResult> UpdateKitchen(
        int id,
        [FromBody] UpdateKitchenRequest request,
        CancellationToken cancellationToken)
    {
        var kitchen = await _dbContext.Kitchens
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (kitchen is null || user is null || user.IsDeleted || user.SystemUser != "Kitchen")
            return NotFound(new { Succeeded = false, Message = "المطبخ غير موجود أو محذوف." });

        if (!await IsValidManagerAsync(request.ManagerId, cancellationToken))
            return BadRequest(new { Succeeded = false, Message = "اختر مدير إنتاج موجودًا في النظام." });

        var name = request.Name.Trim();
        var email = request.Email.Trim();
        var duplicateName = await _userManager.FindByNameAsync(name);
        if (duplicateName is not null && duplicateName.Id != id)
            return BadRequest(new { Succeeded = false, Message = "اسم حساب المطبخ مستخدم مسبقًا." });

        var duplicateEmail = await _userManager.FindByEmailAsync(email);
        if (duplicateEmail is not null && duplicateEmail.Id != id)
            return BadRequest(new { Succeeded = false, Message = "البريد الإلكتروني مستخدم مسبقًا." });

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        user.UserName = name;
        user.Email = email;
        user.IsActive = request.IsActive;
        var identityResult = await _userManager.UpdateAsync(user);
        if (!identityResult.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);
            var errors = string.Join(" ", identityResult.Errors.Select(error => error.Description));
            return BadRequest(new { Succeeded = false, Message = errors });
        }

        kitchen.ManageId = request.ManagerId;
        kitchen.Description = NormalizeDescription(request.Description);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return Ok(new { Succeeded = true, Message = "تم تحديث بيانات المطبخ." });
    }

    [HttpDelete("/Kitchen/{id:int}")]
    public async Task<IActionResult> DeleteKitchen(int id, CancellationToken cancellationToken)
    {
        var kitchen = await _dbContext.Kitchens
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (kitchen is null || user is null || user.IsDeleted || user.SystemUser != "Kitchen")
            return NotFound(new { Succeeded = false, Message = "المطبخ غير موجود أو محذوف." });

        var hasDepartments = await _dbContext.KitchenDepartments
            .AnyAsync(item => item.KitchenId == id, cancellationToken);
        if (hasDepartments)
            return Conflict(new
            {
                Succeeded = false,
                Message = "لا يمكن حذف المطبخ قبل نقل أو حذف أقسام المطبخ المرتبطة به."
            });

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        var now = DateTime.UtcNow;
        kitchen.IsDeleted = true;
        kitchen.DeletedAt = now;
        kitchen.DeletedBy = "System";
        user.IsDeleted = true;
        user.IsActive = false;
        user.DeletedAt = now;
        user.DeletedBy = "System";

        // Keep inventory/account history, but hide the kitchen's dedicated sub-inventory from active lists.
        var subInventory = await _dbContext.SubInventories
            .SingleOrDefaultAsync(item => item.Id == kitchen.SubInventoryId, cancellationToken);
        if (subInventory is not null)
        {
            subInventory.IsDeleted = true;
            subInventory.DeletedAt = now;
            subInventory.DeletedBy = "System";
        }

        var inventory = await _dbContext.Inventories
            .SingleOrDefaultAsync(item => item.Id == kitchen.SubInventoryId, cancellationToken);
        if (inventory is not null)
        {
            inventory.IsDeleted = true;
            inventory.DeletedAt = now;
            inventory.DeletedBy = "System";
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Ok(new { Succeeded = true, Message = "تم حذف المطبخ منطقيًا مع الاحتفاظ بالسجلات التاريخية." });
    }

    private Task<bool> IsValidManagerAsync(int managerId, CancellationToken cancellationToken)
    {
        return _dbContext.ProductionManagers
            .AnyAsync(manager => manager.Id == managerId
                && _dbContext.UsersApplication.Any(user => user.Id == manager.Id && !user.IsDeleted),
                cancellationToken);
    }

    private static string NormalizeDescription(string? description) => description?.Trim() ?? string.Empty;

    public sealed class CreateKitchenRequest
    {
        [Required, StringLength(100, MinimumLength = 1)]
        public string Name { get; init; } = string.Empty;

        [Required, EmailAddress, StringLength(256)]
        public string Email { get; init; } = string.Empty;

        [Required, StringLength(100, MinimumLength = 6)]
        public string Password { get; init; } = string.Empty;

        [Required, Compare(nameof(Password))]
        public string ConfirmPassword { get; init; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int ManagerId { get; init; }

        [StringLength(2000)]
        public string? Description { get; init; }
    }

    public sealed class UpdateKitchenRequest
    {
        [Required, StringLength(100, MinimumLength = 1)]
        public string Name { get; init; } = string.Empty;

        [Required, EmailAddress, StringLength(256)]
        public string Email { get; init; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int ManagerId { get; init; }

        [StringLength(2000)]
        public string? Description { get; init; }

        public bool IsActive { get; init; }
    }

    public sealed class KitchenListItem
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public int ManagerId { get; init; }
        public string? ManagerName { get; init; }
        public int SubInventoryId { get; init; }
        public string? SubInventoryName { get; init; }
        public bool IsActive { get; init; }
    }

    public sealed class KitchenManagerOption
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public bool IsActive { get; init; }
    }

    public sealed class KitchenOptions
    {
        public int? KitchenRoleId { get; init; }
        public IReadOnlyList<KitchenManagerOption> Managers { get; init; } = [];
    }
}
