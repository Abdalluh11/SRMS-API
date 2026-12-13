using FluentValidation;
using SRMS.Core.Features.KitchenCore.Commands.Models;

namespace SRMS.Core.Features.KitchenCore.Commands.Validators;

public sealed class CreateKitchenCommandValidator : AbstractValidator<CreateKitchenCommand>
{
    public CreateKitchenCommandValidator()
    {
        RuleFor(command => command.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("اسم المطبخ مطلوب.")
            .MaximumLength(100).WithMessage("يجب ألا يتجاوز اسم المطبخ 100 حرف.");

        RuleFor(command => command.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("البريد الإلكتروني مطلوب.")
            .EmailAddress().WithMessage("أدخل بريدًا إلكترونيًا صحيحًا.")
            .MaximumLength(256).WithMessage("يجب ألا يتجاوز البريد الإلكتروني 256 حرفًا.");

        RuleFor(command => command.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("كلمة المرور مطلوبة.")
            .MinimumLength(6).WithMessage("يجب ألا تقل كلمة المرور عن 6 أحرف.")
            .MaximumLength(100).WithMessage("يجب ألا تتجاوز كلمة المرور 100 حرف.");

        RuleFor(command => command.ConfirmPassword)
            .Equal(command => command.Password).WithMessage("تأكيد كلمة المرور غير مطابق.");

        RuleFor(command => command.ManagerId)
            .GreaterThan(0).WithMessage("اختر مدير إنتاج صالحًا.");

        RuleFor(command => command.Description)
            .MaximumLength(2000).WithMessage("يجب ألا يتجاوز الوصف 2000 حرف.");
    }
}

public sealed class UpdateKitchenCommandValidator : AbstractValidator<UpdateKitchenCommand>
{
    public UpdateKitchenCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0).WithMessage("رقم المطبخ غير صالح.");

        RuleFor(command => command.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("اسم المطبخ مطلوب.")
            .MaximumLength(100).WithMessage("يجب ألا يتجاوز اسم المطبخ 100 حرف.");

        RuleFor(command => command.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("البريد الإلكتروني مطلوب.")
            .EmailAddress().WithMessage("أدخل بريدًا إلكترونيًا صحيحًا.")
            .MaximumLength(256).WithMessage("يجب ألا يتجاوز البريد الإلكتروني 256 حرفًا.");

        RuleFor(command => command.ManagerId)
            .GreaterThan(0).WithMessage("اختر مدير إنتاج صالحًا.");

        RuleFor(command => command.Description)
            .MaximumLength(2000).WithMessage("يجب ألا يتجاوز الوصف 2000 حرف.");
    }
}

public sealed class DeleteKitchenCommandValidator : AbstractValidator<DeleteKitchenCommand>
{
    public DeleteKitchenCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0).WithMessage("رقم المطبخ غير صالح.");
    }
}
