using Microsoft.EntityFrameworkCore;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Abstracts;
using SRMS.Infrustructure.Context;
using SRMS.Infrustructure.InfrustructureBases;

namespace SRMS.Infrustructure.Repositories
{
    public class EmployeeRepository : BaseEntityGenericRepositoryAsync<Employee>, IEmployeeRepository
    {
        #region Fields
        private readonly DbSet<Employee> _employees;
        #endregion

        #region Constructor
        public EmployeeRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _employees = dbContext.Set<Employee>();
        }

        public async Task<Employee?> GetEmployeeByUserId(int userId)
        {
            return await _employees.FirstOrDefaultAsync(e => e.Id == userId);
        }






        #endregion

        #region Handle Functions
        public async Task<List<Employee>> GetEntityListAsync()
        {
            return await _employees.ToListAsync();
        }
        #endregion
    }
}
