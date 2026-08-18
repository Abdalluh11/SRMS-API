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
    public class EmployeeShiftRepository : BaseEntityGenericRepositoryAsync<EmployeeShift>, IEmployeeShiftRepository
    {
        #region Fields
        private readonly DbSet<EmployeeShift> _employeeShift;
        #endregion

        #region Constructor
        public EmployeeShiftRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _employeeShift = dbContext.Set<EmployeeShift>();
        }



        #endregion
        public async Task<List<EmployeeShift>> GetEntityListAsync()
        {
            return await _employeeShift.ToListAsync();
        }


    }
}
