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
    public class OtherEmployeeRepository : BaseEntityGenericRepositoryAsync<OtherEmployee>, IOtherEmployeeRepository
    {
        #region Fields
        private readonly DbSet<OtherEmployee> _otherEmployee;
        #endregion

        #region Constructor
        public OtherEmployeeRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _otherEmployee = dbContext.Set<OtherEmployee>();
        }

        #endregion

        #region Handle Functions
      

        public async Task<List<OtherEmployee>> GetEntityListAsync()
        {
            return await _otherEmployee.ToListAsync();
        }

        public async Task<OtherEmployee?> GetOtherEmployeeByUserId(int userId)
        {
            return await _otherEmployee.FirstOrDefaultAsync(e => e.Id == userId);
        }
        #endregion
    }
}
