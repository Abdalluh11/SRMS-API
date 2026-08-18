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
    public class EmployeeMealRepository : BaseEntityGenericRepositoryAsync<EmployeeMeal>, IEmployeeMealRepository
    {
        #region Fields
        private readonly DbSet<EmployeeMeal> _employeeMeal;
        #endregion

        #region Constructor
        public EmployeeMealRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _employeeMeal = dbContext.Set<EmployeeMeal>();
        }



        #endregion
        public async Task<List<EmployeeMeal>> GetEntityListAsync()
        {
            return await _employeeMeal.ToListAsync();
        }


    }
}
