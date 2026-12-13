using SRMS.Data.DTOs;

namespace SRMS.Service.Abstracts;

public interface IEmployeeManagementService
{
    Task<string> UpdateAsync(UpdateEmployeeData employee, CancellationToken cancellationToken);
    Task<string> SoftDeleteAsync(int employeeId, CancellationToken cancellationToken);
}
