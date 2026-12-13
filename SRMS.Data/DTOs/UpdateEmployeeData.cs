namespace SRMS.Data.DTOs;

public sealed class UpdateEmployeeData
{
    public int Id { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string MiddleName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public decimal? Salary { get; init; }
    public int DepartmentId { get; init; }
    public bool IsActive { get; init; }
}
