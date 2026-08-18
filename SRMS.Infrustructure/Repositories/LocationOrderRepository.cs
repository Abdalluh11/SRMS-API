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
    public class LocationOrderRepository : BaseEntityGenericRepositoryAsync<LocationOrder>, ILocationOrderRepository
    {
        #region Fields
        private readonly DbSet<LocationOrder> _locationOrder;
        #endregion

        #region Constructor
        public LocationOrderRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _locationOrder = dbContext.Set<LocationOrder>();
        }

      
        public async Task<List<LocationOrder>> GetEntityListAsync()
        {
            return await _locationOrder.ToListAsync();
        }

        #endregion
    }
}
