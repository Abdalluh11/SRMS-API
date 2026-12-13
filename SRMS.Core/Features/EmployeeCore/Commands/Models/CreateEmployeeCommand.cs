using MediatR;
using SRMS.Core.Bases;

namespace SRMS.Core.Features.EmployeeCore.Commands.Models;

public sealed class CreateEmployeeCommand : IRequest<Response<string>>
{
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public decimal? Salary { get; set; }
    public string JobName { get; set; } = "OtherEmployee";
    public int DepartmentId { get; set; }
}
