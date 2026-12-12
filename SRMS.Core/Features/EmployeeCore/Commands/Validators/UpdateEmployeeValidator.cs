using FluentValidation;
using SRMS.Core.Features.EmployeeCore.Commands.Models;

namespace SRMS.Core.Features.EmployeeCore.Commands.Validators;

public sealed class UpdateEmployeeValidator : AbstractValidator<UpdateEmployeeCommand>
{
    public UpdateEmployeeValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0).WithMessage("معرّف الموظف غير صالح.");
        RuleFor(command => command.UserName)
            .NotEmpty().WithMessage("اسم المستخدم مطلوب.")
            .MaximumLength(100).WithMessage("يجب ألا يتجاوز اسم المستخدم 100 حرف.");
        RuleFor(command => command.Email)
            .NotEmpty().WithMessage("البريد الإلكتروني مطلوب.")
            .EmailAddress().WithMessage("صيغة البريد الإلكتروني غير صحيحة.")
            .MaximumLength(256);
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
        RuleFor(command => command.DepartmentId)
            .GreaterThan(0).WithMessage("اختر قسمًا صالحًا.");
    }
}
