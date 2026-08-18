using SRMS.Data.Entities;
using SRMS.Infrustructure.InfrustructureBases;

namespace SRMS.Infrustructure.Abstracts
{
    public interface IEmployeeRepository : IBaseEntityGenericRepositoryAsync<Employee>
    {
        Task<List<Employee>> GetEntityListAsync();
        Task<Employee?> GetEmployeeByUserId(int userId);
    }
}
