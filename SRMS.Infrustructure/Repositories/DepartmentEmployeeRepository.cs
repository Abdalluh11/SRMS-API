using Microsoft.EntityFrameworkCore;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Abstracts;
using SRMS.Infrustructure.Context;
using SRMS.Infrustructure.InfrustructureBases;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Infrustructure.Repositories
{
    public class DepartmentEmployeeRepository : BaseEntityGenericRepositoryAsync<DepartmentEmployee>, IDepartmentEmployeeRepository
    {
        #region Fields
        private readonly DbSet<DepartmentEmployee> _departmentEmployee;
        #endregion

        #region Constructor
        public DepartmentEmployeeRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _departmentEmployee = dbContext.Set<DepartmentEmployee>();
        }

        #endregion

        #region Handle Functions


      
        public async Task<List<DepartmentEmployee>> GetEntityListAsync()
        {
            return await _departmentEmployee.ToListAsync();
        }

        public Task<IDbContextTransaction> BeginSerializableTransactionAsync()
        {
            return _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        }
        #endregion
    }
}
