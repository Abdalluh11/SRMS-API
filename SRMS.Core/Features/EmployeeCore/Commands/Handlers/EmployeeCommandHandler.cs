using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.ApplicationUser.Commands.Models;
using SRMS.Core.Features.EmployeeCore.Commands.Models;
using SRMS.Core.Resources;
using SRMS.Data.DTOs;
using SRMS.Data.Entities.Identity;
using SRMS.Service.Abstracts;

namespace SRMS.Core.Features.EmployeeCore.Commands.Handlers;

public sealed class EmployeeCommandHandler : ResponseHandler,
    IRequestHandler<CreateEmployeeCommand, Response<string>>,
    IRequestHandler<UpdateEmployeeCommand, Response<string>>,
    IRequestHandler<DeleteEmployeeCommand, Response<string>>
{
    private readonly ISender _sender;
    private readonly RoleManager<Role> _roleManager;
    private readonly IDepartmentEmployeeService _departmentService;
    private readonly IEmployeeManagementService _employeeManagementService;

    public EmployeeCommandHandler(
        IStringLocalizer<SharedResources> localizer,
        ISender sender,
        RoleManager<Role> roleManager,
        IDepartmentEmployeeService departmentService,
        IEmployeeManagementService employeeManagementService) : base(localizer)
    {
        _sender = sender;
        _roleManager = roleManager;
        _departmentService = departmentService;
        _employeeManagementService = employeeManagementService;
    }

    public async Task<Response<string>> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        if (await _roleManager.FindByIdAsync(request.RoleId.ToString()) is null)
            return BadRequest<string>("الدور المحدد غير موجود.");

        if (await _departmentService.Get_ByIdAsync(request.DepartmentId) is null)
            return BadRequest<string>("القسم المحدد غير موجود أو غير نشط.");

        // المسار الحالي ينشئ Identity User وParty وEmployee والحساب المحاسبي وسجل المسمى الفرعي ضمن transaction.
        return await _sender.Send(new AddUserCommand
        {
            UserName = request.UserName.Trim(),
            Email = request.Email.Trim(),
            Password = request.Password,
            ConfirmPassword = request.ConfirmPassword,
            UserType = "Party",
            PartyTypePos = "Employee",
            roleId = request.RoleId,
            FirstName = request.FirstName.Trim(),
            MiddleName = request.MiddleName.Trim(),
            LastName = request.LastName.Trim(),
            Phone = request.Phone?.Trim(),
            Salary = request.Salary,
            JobName = request.JobName,
            DepartmentId = request.DepartmentId
        }, cancellationToken);
    }

    public async Task<Response<string>> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var result = await _employeeManagementService.UpdateAsync(new UpdateEmployeeData
        {
            Id = request.Id,
            UserName = request.UserName,
            Email = request.Email,
            FirstName = request.FirstName,
            MiddleName = request.MiddleName,
            LastName = request.LastName,
            Phone = request.Phone,
            Salary = request.Salary,
            DepartmentId = request.DepartmentId,
            IsActive = request.IsActive
        }, cancellationToken);

        return result switch
        {
            "Success" => Updated<string>("تم تحديث بيانات الموظف."),
            "NotFound" => NotFound<string>("الموظف غير موجود أو محذوف."),
            "DepartmentNotFound" => BadRequest<string>("القسم المحدد غير موجود أو غير نشط."),
            "UserNameExists" => BadRequest<string>("اسم المستخدم مستخدم مسبقًا."),
            "EmailExists" => BadRequest<string>("البريد الإلكتروني مستخدم مسبقًا."),
            _ => BadRequest<string>(result)
        };
    }

    public async Task<Response<string>> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        var result = await _employeeManagementService.SoftDeleteAsync(request.Id, cancellationToken);
        return result switch
        {
            "Success" => Deleted<string>("تم حذف الموظف منطقيًا مع الاحتفاظ بالبيانات والسجلات المرتبطة."),
            "NotFound" => NotFound<string>("الموظف غير موجود أو محذوف سابقًا."),
            "AccountBalanceNotZero" => BadRequest<string>("لا يمكن حذف الموظف؛ يجب أن يكون رصيد حسابه المحاسبي صفرًا أولًا."),
            "AccountBalanceUnavailable" => BadRequest<string>("تعذر التحقق من رصيد حساب الموظف؛ لم يتم حذف الموظف."),
            _ => BadRequest<string>("تعذر حذف الموظف.")
        };
    }
}
