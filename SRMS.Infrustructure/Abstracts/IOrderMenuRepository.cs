using SRMS.Data.Entities;
using SRMS.Infrustructure.InfrustructureBases;

namespace SRMS.Infructructure.Abstracts
{
    public interface IOrderMenuRepository : IGenericRepositoryAsync<OrderMenu>
    {
        Task<List<OrderMenu>> GetEntityListAsync();
    }
}
