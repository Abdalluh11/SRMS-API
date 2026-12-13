using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Infrustructure.Context;
using SRMS.Service.Abstracts;
using SRMS.Service.Models;
using System.Net.Mail;

namespace SRMS.Service.Implementations;

public sealed class KitchenDepartmentManagementService : IKitchenDepartmentManagementService
{
    private const string UserType = "KitchenDepartment";
    private readonly SRMSDbContext _context;
    private readonly IApplicationUserService _applicationUserService;
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;

    public KitchenDepartmentManagementService(
        SRMSDbContext context,
        IApplicationUserService applicationUserService,
        UserManager<User> userManager,
        RoleManager<Role> roleManager)
    {
        _context = context;
        _applicationUserService = applicationUserService;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<List<KitchenDepartmentManagementDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var departments = await _context.KitchenDepartments.AsNoTracking()
            .Where(item => !item.IsDeleted)
            .OrderBy(item => item.Name)
            .ToListAsync(cancellationToken);
        var ids = departments.Select(item => item.Id).ToHashSet();
        var users = await _context.UsersApplication.AsNoTracking()
            .Where(item => ids.Contains(item.Id) && !item.IsDeleted && item.SystemUser == UserType)
            .ToDictionaryAsync(item => item.Id, cancellationToken);
        var kitchens = await _context.Kitchens.AsNoTracking()
            .Where(item => departments.Select(department => department.KitchenId).Contains(item.Id) && !item.IsDeleted)
            .ToDictionaryAsync(item => item.Id, cancellationToken);
        var kitchenUserIds = kitchens.Values.Select(item => item.Id).ToHashSet();
        var kitchenUsers = await _context.UsersApplication.AsNoTracking()
            .Where(item => kitchenUserIds.Contains(item.Id) && !item.IsDeleted && item.SystemUser == "Kitchen")
            .ToDictionaryAsync(item => item.Id, cancellationToken);
        var inventoryIds = departments.Select(item => item.SubInventoryId).ToHashSet();
        var inventories = await _context.Inventories.AsNoTracking()
            .Where(item => inventoryIds.Contains(item.Id) && !item.IsDeleted)
            .ToDictionaryAsync(item => item.Id, cancellationToken);
        var products = await _context.Products.AsNoTracking()
            .Where(item => ids.Contains(item.KitchenDepartmentId) && !item.IsDeleted)
            .ToListAsync(cancellationToken);

        return departments.Where(department => users.ContainsKey(department.Id)).Select(department =>
        {
            users.TryGetValue(department.Id, out var user);
            kitchens.TryGetValue(department.KitchenId, out var kitchen);
            kitchenUsers.TryGetValue(department.KitchenId, out var kitchenUser);
            inventories.TryGetValue(department.SubInventoryId, out var inventory);
            return new KitchenDepartmentManagementDto
            {
                Id = department.Id,
                Name = department.Name,
                UserName = user?.UserName ?? string.Empty,
                Email = user?.Email ?? string.Empty,
                KitchenId = department.KitchenId,
                KitchenName = kitchenUser?.UserName ?? (kitchen is null ? null : $"مطبخ #{kitchen.Id}"),
                SubInventoryId = department.SubInventoryId,
                SubInventoryName = inventory?.Name,
                IsActive = user?.IsActive ?? true,
                Products = products.Where(product => product.KitchenDepartmentId == department.Id)
                    .Select(product => new KitchenDepartmentProductDto
                    {
                        Id = product.Id,
                        Name = product.Name ?? string.Empty,
                        Description = product.Description,
                        ImageUrl = product.ImageUrl
                    }).ToList()
            };
        }).ToList();
    }

    public async Task<KitchenDepartmentManagementOptionsDto> GetOptionsAsync(CancellationToken cancellationToken)
    {
        var role = await _roleManager.FindByNameAsync(UserType);
        var kitchens = await (
            from kitchen in _context.Kitchens.AsNoTracking()
            join user in _context.UsersApplication.AsNoTracking().Where(item => !item.IsDeleted)
                on kitchen.Id equals user.Id
            where !kitchen.IsDeleted && user.SystemUser == "Kitchen"
            orderby user.UserName
            select new KitchenDepartmentKitchenOptionDto
            {
                Id = kitchen.Id,
                Name = user.UserName ?? $"مطبخ #{kitchen.Id}",
                IsActive = user.IsActive ?? true
            }).ToListAsync(cancellationToken);

        return new KitchenDepartmentManagementOptionsDto
        {
            KitchenDepartmentRoleId = role?.Id,
            Kitchens = kitchens
        };
    }

    public async Task<KitchenOperationResult> CreateAsync(
        KitchenDepartmentCreateDto request,
        CancellationToken cancellationToken)
    {
        var validation = ValidateCreateRequest(request);
        if (validation is not null)
            return validation;

        if (!await IsKitchenAsync(request.KitchenId, cancellationToken))
            return new KitchenOperationResult("InvalidKitchen", "اختر مطبخًا موجودًا ونشطًا في النظام.");

        var role = await _roleManager.FindByNameAsync(UserType);
        if (role is null)
            return new KitchenOperationResult("RoleMissing", "دور KitchenDepartment غير مهيأ في النظام.");

        var result = await _applicationUserService.AddAsync(new UserDTOs
        {
            UserName = request.UserName.Trim(),
            Email = request.Email.Trim(),
            Password = request.Password,
            ConfirmPassword = request.ConfirmPassword,
            UserType = UserType,
            roleId = role.Id,
            KitchenId = request.KitchenId,
            Name = request.Name.Trim(),
            IsActive = true
        });

        return result switch
        {
            "Success" => new KitchenOperationResult("Success", "تمت إضافة القسم وإنشاء حسابه ومخزنه الفرعي المرتبط."),
            "EmailIsExist" => new KitchenOperationResult("DuplicateEmail", "البريد الإلكتروني مستخدم مسبقًا."),
            "UserNameIsExist" => new KitchenOperationResult("DuplicateUserName", "اسم المستخدم مستخدم مسبقًا."),
            "RoleIsNotExist" => new KitchenOperationResult("RoleMissing", "دور KitchenDepartment غير مهيأ في النظام."),
            _ => new KitchenOperationResult("Failed", string.IsNullOrWhiteSpace(result) ? "تعذّرت إضافة القسم." : result)
        };
    }

    public async Task<KitchenOperationResult> UpdateAsync(
        KitchenDepartmentUpdateDto request,
        CancellationToken cancellationToken)
    {
        var validation = ValidateCommonRequest(request.Name, request.UserName, request.Email);
        if (validation is not null)
            return validation;

        var department = await _context.KitchenDepartments.FirstOrDefaultAsync(item => item.Id == request.Id, cancellationToken);
        var user = await _userManager.FindByIdAsync(request.Id.ToString());
        if (department is null || user is null || department.IsDeleted || user.IsDeleted || user.SystemUser != UserType)
            return new KitchenOperationResult("NotFound", "قسم المطبخ غير موجود أو محذوف.");
        if (!await IsKitchenAsync(request.KitchenId, cancellationToken))
            return new KitchenOperationResult("InvalidKitchen", "اختر مطبخًا موجودًا ونشطًا في النظام.");

        var userName = request.UserName.Trim();
        var email = request.Email.Trim();
        var duplicateUserName = await _userManager.Users.FirstOrDefaultAsync(item => item.UserName == userName && item.Id != user.Id, cancellationToken);
        if (duplicateUserName is not null)
            return new KitchenOperationResult("DuplicateUserName", "اسم المستخدم مستخدم مسبقًا.");
        var duplicateEmail = await _userManager.Users.FirstOrDefaultAsync(item => item.Email == email && item.Id != user.Id, cancellationToken);
        if (duplicateEmail is not null)
            return new KitchenOperationResult("DuplicateEmail", "البريد الإلكتروني مستخدم مسبقًا.");

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            user.UserName = userName;
            user.Email = email;
            user.IsActive = request.IsActive;
            department.Name = request.Name.Trim();
            department.KitchenId = request.KitchenId;
            var identityResult = await _userManager.UpdateAsync(user);
            if (!identityResult.Succeeded)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new KitchenOperationResult("Failed", string.Join(" ", identityResult.Errors.Select(error => error.Description)));
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return new KitchenOperationResult("Success", "تم تحديث بيانات القسم وحالة الحساب.");
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            return new KitchenOperationResult("Failed", "تعذّر تحديث بيانات قسم المطبخ.");
        }
    }

    public async Task<KitchenOperationResult> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var department = await _context.KitchenDepartments.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (department is null || user is null || department.IsDeleted || user.IsDeleted || user.SystemUser != UserType)
            return new KitchenOperationResult("NotFound", "قسم المطبخ غير موجود أو محذوف.");

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var now = DateTime.UtcNow;
            user.IsDeleted = true;
            user.IsActive = false;
            user.DeletedAt = now;
            user.DeletedBy = "System";
            department.IsDeleted = true;
            department.DeletedAt = now;
            department.DeletedBy = "System";

            var subInventory = await _context.SubInventories.FirstOrDefaultAsync(item => item.Id == department.SubInventoryId, cancellationToken);
            if (subInventory is not null)
            {
                subInventory.IsDeleted = true;
                subInventory.DeletedAt = now;
                subInventory.DeletedBy = "System";
            }
            var inventory = await _context.Inventories.FirstOrDefaultAsync(item => item.Id == department.SubInventoryId, cancellationToken);
            if (inventory is not null)
            {
                inventory.IsDeleted = true;
                inventory.DeletedAt = now;
                inventory.DeletedBy = "System";
                var account = await _context.Accounts.FirstOrDefaultAsync(item => item.Id == inventory.AccountId, cancellationToken);
                if (account is not null)
                {
                    account.IsDeleted = true;
                    account.DeletedAt = now;
                    account.DeletedBy = "System";
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return new KitchenOperationResult("Success", "تم حذف القسم منطقيًا وتعطيل حسابه وأرشفة مخزنه الفرعي.");
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            return new KitchenOperationResult("Failed", "تعذّر حذف قسم المطبخ.");
        }
    }

    private Task<bool> IsKitchenAsync(int kitchenId, CancellationToken cancellationToken)
    {
        return (
            from kitchen in _context.Kitchens.AsNoTracking()
            join user in _context.UsersApplication.AsNoTracking() on kitchen.Id equals user.Id
            where kitchen.Id == kitchenId && !kitchen.IsDeleted && !user.IsDeleted && user.SystemUser == "Kitchen" && (user.IsActive ?? true)
            select kitchen.Id).AnyAsync(cancellationToken);
    }

    private static KitchenOperationResult? ValidateCreateRequest(KitchenDepartmentCreateDto request)
    {
        var commonValidation = ValidateCommonRequest(request.Name, request.UserName, request.Email);
        if (commonValidation is not null)
            return commonValidation;
        if (request.Password.Length is < 6 or > 100)
            return new KitchenOperationResult("InvalidInput", "كلمة المرور يجب أن تكون بين 6 و100 أحرف.");
        if (request.Password != request.ConfirmPassword)
            return new KitchenOperationResult("InvalidInput", "تأكيد كلمة المرور غير مطابق.");
        return null;
    }

    private static KitchenOperationResult? ValidateCommonRequest(string name, string userName, string email)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 255)
            return new KitchenOperationResult("InvalidInput", "اسم القسم مطلوب وبحد أقصى 255 حرفًا.");
        if (string.IsNullOrWhiteSpace(userName) || userName.Trim().Length > 100)
            return new KitchenOperationResult("InvalidInput", "اسم المستخدم مطلوب وبحد أقصى 100 حرف.");
        if (string.IsNullOrWhiteSpace(email) || email.Trim().Length > 256)
            return new KitchenOperationResult("InvalidInput", "البريد الإلكتروني مطلوب.");
        try
        {
            _ = new MailAddress(email.Trim());
        }
        catch (FormatException)
        {
            return new KitchenOperationResult("InvalidInput", "أدخل بريدًا إلكترونيًا صحيحًا.");
        }
        return null;
    }
}
