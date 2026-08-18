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
    public class PosSaleRepository : BaseEntityGenericRepositoryAsync<PosSale>, IPosSaleRepository
    {
        #region Fields
        private readonly DbSet<PosSale> _posSale;
        #endregion

        #region Constructor
        public PosSaleRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _posSale = dbContext.Set<PosSale>();
        }

        #endregion

        #region Handle Functions


        public async Task<List<PosSale>> GetEntityListAsync()
        {
            return await _posSale.ToListAsync();
        }
        #endregion
    }
}
