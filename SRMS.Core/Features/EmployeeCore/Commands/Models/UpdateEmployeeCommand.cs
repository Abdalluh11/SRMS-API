using MediatR;
using SRMS.Core.Bases;

namespace SRMS.Core.Features.EmployeeCore.Commands.Models;

public sealed class UpdateEmployeeCommand : IRequest<Response<string>>
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public decimal? Salary { get; set; }
    public int DepartmentId { get; set; }
    public bool IsActive { get; set; }
}
