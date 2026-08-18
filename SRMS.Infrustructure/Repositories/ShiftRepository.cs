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
    public class ShiftRepository : BaseEntityGenericRepositoryAsync<Shift>, IShiftRepository
    {
        #region Fields
        private readonly DbSet<Shift> _shift;
        #endregion

        #region Constructor
        public ShiftRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _shift = dbContext.Set<Shift>();
        }

        #endregion

        #region Handle Functions


        public async Task<List<Shift>> GetEntityListAsync()
        {
            return await _shift.ToListAsync();
        }
        #endregion
    }
}
