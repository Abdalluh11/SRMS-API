using SRMS.Data.DTOs;
using SRMS.Service.Models;

namespace SRMS.Service.Abstracts;

public interface IKitchenService
{
    Task<List<KitchenManagementDto>> GetAllForManagementAsync(CancellationToken cancellationToken);
    Task<KitchenManagementOptionsDto> GetManagementOptionsAsync(CancellationToken cancellationToken);
    Task<KitchenOperationResult> CreateForManagementAsync(KitchenCreateDto request, CancellationToken cancellationToken);
    Task<KitchenOperationResult> UpdateForManagementAsync(KitchenUpdateDto request, CancellationToken cancellationToken);
    Task<KitchenOperationResult> DeleteForManagementAsync(int kitchenId, CancellationToken cancellationToken);
}
