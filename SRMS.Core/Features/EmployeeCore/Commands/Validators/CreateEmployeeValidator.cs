using FluentValidation;
using SRMS.Core.Features.EmployeeCore.Commands.Models;

namespace SRMS.Core.Features.EmployeeCore.Commands.Validators;

public sealed class CreateEmployeeValidator : AbstractValidator<CreateEmployeeCommand>
{
    private static readonly string[] SupportedJobNames =
    [
        "Admin",
        "Cashier",
        "DeliveryPerson",
        "InventoryManager",
        "ProductionManager",
        "OtherEmployee"
    ];

    public CreateEmployeeValidator()
    {
        RuleFor(command => command.UserName)
            .NotEmpty().WithMessage("اسم المستخدم مطلوب.")
            .MaximumLength(100).WithMessage("يجب ألا يتجاوز اسم المستخدم 100 حرف.");
        RuleFor(command => command.Email)
            .NotEmpty().WithMessage("البريد الإلكتروني مطلوب.")
            .EmailAddress().WithMessage("صيغة البريد الإلكتروني غير صحيحة.")
            .MaximumLength(256);
        RuleFor(command => command.Password)
            .NotEmpty().WithMessage("كلمة المرور مطلوبة.")
            .MinimumLength(8).WithMessage("يجب أن تتكون كلمة المرور من 8 أحرف على الأقل.");
        RuleFor(command => command.ConfirmPassword)
            .Equal(command => command.Password).WithMessage("تأكيد كلمة المرور غير مطابق.");
        RuleFor(command => command.RoleId)
            .GreaterThan(0).WithMessage("اختر دورًا صالحًا.");
        RuleFor(command => command.FirstName)
            .NotEmpty().WithMessage("الاسم الأول مطلوب.")
            .MaximumLength(255);
        RuleFor(command => command.MiddleName)
            .MaximumLength(255);
        RuleFor(command => command.LastName)
            .NotEmpty().WithMessage("اسم العائلة مطلوب.")
            .MaximumLength(255);
        RuleFor(command => command.Phone)
            .MaximumLength(255);
        RuleFor(command => command.Salary)
            .GreaterThanOrEqualTo(0).When(command => command.Salary.HasValue)
            .Must(value => !value.HasValue || value.Value == decimal.Truncate(value.Value))
            .WithMessage("الراتب يجب أن يكون عددًا صحيحًا غير سالب وفق دقة العمود الحالي.");
        RuleFor(command => command.JobName)
            .Must(jobName => SupportedJobNames.Contains(jobName, StringComparer.Ordinal))
            .WithMessage("المسمى الوظيفي غير مدعوم.");
        RuleFor(command => command.DepartmentId)
            .GreaterThan(0).WithMessage("اختر قسمًا صالحًا.");
    }
}
