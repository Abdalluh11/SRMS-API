using SRMS.Data.DTOs;
using SRMS.Service.Models;

namespace SRMS.Service.Abstracts;

public interface IKitchenDepartmentManagementService
{
    Task<List<KitchenDepartmentManagementDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<KitchenDepartmentManagementOptionsDto> GetOptionsAsync(CancellationToken cancellationToken);
    Task<KitchenOperationResult> CreateAsync(KitchenDepartmentCreateDto request, CancellationToken cancellationToken);
    Task<KitchenOperationResult> UpdateAsync(KitchenDepartmentUpdateDto request, CancellationToken cancellationToken);
    Task<KitchenOperationResult> DeleteAsync(int id, CancellationToken cancellationToken);
}
