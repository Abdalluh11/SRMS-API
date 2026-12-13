using Microsoft.AspNetCore.Identity;
using SRMS.Data.DTOs;
using SRMS.Data.Entities.Identity;
using SRMS.Infrustructure.Abstracts;
using SRMS.Service.Abstracts;
using SRMS.Service.Models;

namespace SRMS.Service.Implementations;

public sealed class KitchenService : IKitchenService
{
    private const string KitchenUserType = "Kitchen";
    private readonly IKitchenRepository _kitchenRepository;
    private readonly IApplicationUserService _applicationUserService;
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<Role> _roleManager;

    public KitchenService(
        IKitchenRepository kitchenRepository,
        IApplicationUserService applicationUserService,
        UserManager<User> userManager,
        RoleManager<Role> roleManager)
    {
        _kitchenRepository = kitchenRepository;
        _applicationUserService = applicationUserService;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public Task<List<KitchenManagementDto>> GetAllForManagementAsync(CancellationToken cancellationToken)
    {
        return _kitchenRepository.GetAllForManagementAsync(cancellationToken);
    }

    public async Task<KitchenManagementOptionsDto> GetManagementOptionsAsync(CancellationToken cancellationToken)
    {
        var kitchenRole = await _roleManager.FindByNameAsync(KitchenUserType);
        var managers = await _kitchenRepository.GetProductionManagerOptionsAsync(cancellationToken);
        return new KitchenManagementOptionsDto
        {
            KitchenRoleId = kitchenRole?.Id,
            Managers = managers
        };
    }

    public async Task<KitchenOperationResult> CreateForManagementAsync(
        KitchenCreateDto request,
        CancellationToken cancellationToken)
    {
        if (!await _kitchenRepository.IsProductionManagerAsync(request.ManagerId, cancellationToken))
            return new KitchenOperationResult("InvalidManager", "اختر مدير إنتاج موجودًا في النظام.");

        var kitchenRole = await _roleManager.FindByNameAsync(KitchenUserType);
        if (kitchenRole is null)
            return new KitchenOperationResult("KitchenRoleMissing", "دور Kitchen غير مهيأ في النظام.");

        var result = await _applicationUserService.AddAsync(new UserDTOs
        {
            UserName = request.Name.Trim(),
            Email = request.Email.Trim(),
            Password = request.Password,
            ConfirmPassword = request.ConfirmPassword,
            UserType = KitchenUserType,
            roleId = kitchenRole.Id,
            ManageId = request.ManagerId,
            Description = request.Description?.Trim() ?? string.Empty,
            IsActive = true
        });

        return result switch
        {
            "Success" => new KitchenOperationResult("Success", "تمت إضافة المطبخ وإنشاء مخزنه الفرعي المرتبط."),
            "EmailIsExist" => new KitchenOperationResult("DuplicateEmail", "البريد الإلكتروني مستخدم مسبقًا."),
            "UserNameIsExist" => new KitchenOperationResult("DuplicateName", "اسم حساب المطبخ مستخدم مسبقًا."),
            "RoleIsNotExist" => new KitchenOperationResult("KitchenRoleMissing", "دور Kitchen غير مهيأ في النظام."),
            _ => new KitchenOperationResult("Failed", string.IsNullOrWhiteSpace(result) ? "تعذّر إضافة المطبخ." : result)
        };
    }

    public async Task<KitchenOperationResult> UpdateForManagementAsync(
        KitchenUpdateDto request,
        CancellationToken cancellationToken)
    {
        var kitchen = await _kitchenRepository.GetKitchenByUserId(request.Id);
        var user = await _userManager.FindByIdAsync(request.Id.ToString());
        if (kitchen is null || user is null || user.IsDeleted || user.SystemUser != KitchenUserType)
            return new KitchenOperationResult("NotFound", "المطبخ غير موجود أو محذوف.");

        if (!await _kitchenRepository.IsProductionManagerAsync(request.ManagerId, cancellationToken))
            return new KitchenOperationResult("InvalidManager", "اختر مدير إنتاج موجودًا في النظام.");

        var name = request.Name.Trim();
        var email = request.Email.Trim();
        var duplicateName = await _userManager.FindByNameAsync(name);
        if (duplicateName is not null && duplicateName.Id != user.Id)
            return new KitchenOperationResult("DuplicateName", "اسم حساب المطبخ مستخدم مسبقًا.");

        var duplicateEmail = await _userManager.FindByEmailAsync(email);
        if (duplicateEmail is not null && duplicateEmail.Id != user.Id)
            return new KitchenOperationResult("DuplicateEmail", "البريد الإلكتروني مستخدم مسبقًا.");

        await using var transaction = _kitchenRepository.BeginTransaction();
        try
        {
            user.UserName = name;
            user.Email = email;
            user.IsActive = request.IsActive;
            var identityResult = await _userManager.UpdateAsync(user);
            if (!identityResult.Succeeded)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new KitchenOperationResult(
                    "Failed",
                    string.Join(" ", identityResult.Errors.Select(error => error.Description)));
            }

            kitchen.ManageId = request.ManagerId;
            kitchen.Description = request.Description?.Trim() ?? string.Empty;
            await _kitchenRepository.UpdateAsync(kitchen);
            await transaction.CommitAsync(cancellationToken);
            return new KitchenOperationResult("Success", "تم تحديث بيانات المطبخ وحالة الحساب.");
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            return new KitchenOperationResult("Failed", "تعذّر تحديث بيانات المطبخ.");
        }
    }

    public async Task<KitchenOperationResult> DeleteForManagementAsync(
        int kitchenId,
        CancellationToken cancellationToken)
    {
        var kitchen = await _kitchenRepository.GetKitchenByUserId(kitchenId);
        var user = await _userManager.FindByIdAsync(kitchenId.ToString());
        if (kitchen is null || user is null || user.IsDeleted || user.SystemUser != KitchenUserType)
            return new KitchenOperationResult("NotFound", "المطبخ غير موجود أو محذوف.");

        if (await _kitchenRepository.HasKitchenDepartmentsAsync(kitchenId, cancellationToken))
            return new KitchenOperationResult(
                "HasDepartments",
                "لا يمكن حذف المطبخ قبل نقل أو حذف أقسام المطبخ المرتبطة به.");

        await using var transaction = _kitchenRepository.BeginTransaction();
        try
        {
            var now = DateTime.UtcNow;
            user.IsDeleted = true;
            user.IsActive = false;
            user.DeletedAt = now;
            user.DeletedBy = "System";
            var identityResult = await _userManager.UpdateAsync(user);
            if (!identityResult.Succeeded)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new KitchenOperationResult(
                    "Failed",
                    string.Join(" ", identityResult.Errors.Select(error => error.Description)));
            }

            await _kitchenRepository.ArchiveKitchenAndInventoryAsync(kitchen, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return new KitchenOperationResult(
                "Success",
                "تم حذف المطبخ منطقيًا مع الاحتفاظ بالسجلات التاريخية.");
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            return new KitchenOperationResult("Failed", "تعذّر حذف المطبخ.");
        }
    }
}
