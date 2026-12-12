using FluentValidation;
using SRMS.Core.Features.InventoryCore.Commands.Models;

namespace SRMS.Core.Features.InventoryCore.Commands.Validators;

public sealed class CreateInventoryCommandValidator : AbstractValidator<CreateInventoryCommand>
{
    public CreateInventoryCommandValidator()
    {
        RuleFor(command => command.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("اسم المخزن مطلوب.")
            .MaximumLength(255).WithMessage("يجب ألا يتجاوز اسم المخزن 255 حرفًا.");

        RuleFor(command => command.Location)
            .MaximumLength(255).WithMessage("يجب ألا يتجاوز الموقع 255 حرفًا.");

        RuleFor(command => command.Type)
            .Must(type => string.Equals(type?.Trim(), "Main", StringComparison.OrdinalIgnoreCase)
                || string.Equals(type?.Trim(), "Sub", StringComparison.OrdinalIgnoreCase))
            .WithMessage("نوع المخزن يجب أن يكون Main أو Sub.");
    }
}

public sealed class UpdateInventoryCommandValidator : AbstractValidator<UpdateInventoryCommand>
{
    public UpdateInventoryCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0).WithMessage("رقم المخزن غير صالح.");

        RuleFor(command => command.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("اسم المخزن مطلوب.")
            .MaximumLength(255).WithMessage("يجب ألا يتجاوز اسم المخزن 255 حرفًا.");

        RuleFor(command => command.Location)
            .MaximumLength(255).WithMessage("يجب ألا يتجاوز الموقع 255 حرفًا.");
    }
}

public sealed class DeleteInventoryCommandValidator : AbstractValidator<DeleteInventoryCommand>
{
    public DeleteInventoryCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0).WithMessage("رقم المخزن غير صالح.");
    }
}
