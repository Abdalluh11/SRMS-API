using FluentValidation;
using SRMS.Core.Features.DepartmentEmployeeCore.Commands.Models;

namespace SRMS.Core.Features.DepartmentEmployeeCore.Commands.Validators
{
    public class AddDepartmentEmployeeCommandValidator : AbstractValidator<AddDepartmentEmployeeCommand>
    {
        public AddDepartmentEmployeeCommandValidator()
        {
            RuleFor(command => command.Name)
                .Cascade(CascadeMode.Stop)
                .Must(name => !string.IsNullOrWhiteSpace(name))
                .WithMessage("اسم القسم مطلوب.")
                .MaximumLength(255);
        }
    }

    public class EditDepartmentEmployeeCommandValidator : AbstractValidator<EditDepartmentEmployeeCommand>
    {
        public EditDepartmentEmployeeCommandValidator()
        {
            RuleFor(command => command.Id).GreaterThan(0);
            RuleFor(command => command.Name)
                .Cascade(CascadeMode.Stop)
                .Must(name => !string.IsNullOrWhiteSpace(name))
                .WithMessage("اسم القسم مطلوب.")
                .MaximumLength(255);
        }
    }

    public class AssignEmployeeToDepartmentCommandValidator : AbstractValidator<AssignEmployeeToDepartmentCommand>
    {
        public AssignEmployeeToDepartmentCommandValidator()
        {
            RuleFor(command => command.EmployeeId).GreaterThan(0);
            RuleFor(command => command.DepartmentId).GreaterThan(0);
        }
    }
}
