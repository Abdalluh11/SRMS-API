using Microsoft.EntityFrameworkCore;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Abstracts;
using SRMS.Infrustructure.Context;
using SRMS.Infrustructure.InfrustructureBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Infrustructure.Repositories
{
    public class SalaryDueRepository : BaseEntityGenericRepositoryAsync<SalaryDue>, ISalaryDueRepository
    {
        #region Fields
        private readonly DbSet<SalaryDue> _salaryDue;
        #endregion

        #region Constructor
        public SalaryDueRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _salaryDue = dbContext.Set<SalaryDue>();
        }

        #endregion

        #region Handle Functions
        public async Task<List<SalaryDue>> GetEntityListAsync()
        {
            return await _salaryDue.ToListAsync();
        }
        #endregion
    }
}
