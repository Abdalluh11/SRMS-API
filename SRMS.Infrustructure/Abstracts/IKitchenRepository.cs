using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Infrustructure.InfrustructureBases;

namespace SRMS.Infrustructure.Abstracts;

public interface IKitchenRepository : IBaseEntityGenericRepositoryAsync<Kitchen>
{
    Task<List<Kitchen>> GetEntityListAsync();
    Task<Kitchen?> GetKitchenByUserId(int userId);
    Task<List<KitchenManagementDto>> GetAllForManagementAsync(CancellationToken cancellationToken);
    Task<List<KitchenManagerOptionDto>> GetProductionManagerOptionsAsync(CancellationToken cancellationToken);
    Task<bool> IsProductionManagerAsync(int managerId, CancellationToken cancellationToken);
    Task<bool> HasKitchenDepartmentsAsync(int kitchenId, CancellationToken cancellationToken);
    Task ArchiveKitchenAndInventoryAsync(Kitchen kitchen, CancellationToken cancellationToken);
}
