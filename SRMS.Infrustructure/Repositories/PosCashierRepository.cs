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
    public class PosCashierRepository : BaseEntityGenericRepositoryAsync<PosCashier>, IPosCashierRepository
    {
        #region Fields
        private readonly DbSet<PosCashier> _posCashier;
        #endregion

        #region Constructor
        public PosCashierRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _posCashier = dbContext.Set<PosCashier>();
        }

        #endregion

        #region Handle Functions
        public async Task<List<PosCashier>> GetEntityListAsync()
        {
            return await _posCashier.ToListAsync();
        }

        
        #endregion
    }
}
