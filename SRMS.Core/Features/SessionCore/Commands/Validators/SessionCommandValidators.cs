using FluentValidation;
using SRMS.Core.Features.SessionCore.Commands.Models;

namespace SRMS.Core.Features.SessionCore.Commands.Validators;

public sealed class CreateSessionCommandValidator : AbstractValidator<CreateSessionCommand>
{
    public CreateSessionCommandValidator()
    {
        RuleFor(command => command.UserName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(command => command.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(command => command.Password)
            .NotEmpty();

        RuleFor(command => command.ConfirmPassword)
            .Equal(command => command.Password);

        RuleFor(command => command.TableNumber)
            .NotEmpty()
            .MaximumLength(255);
    }
}

public sealed class UpdateSessionCommandValidator : AbstractValidator<UpdateSessionCommand>
{
    public UpdateSessionCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0);

        RuleFor(command => command.TableNumber)
            .NotEmpty()
            .MaximumLength(255);
    }
}
