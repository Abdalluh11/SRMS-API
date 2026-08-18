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
    public class KitchenRepository : BaseEntityGenericRepositoryAsync<Kitchen>, IKitchenRepository
    {
        #region Fields
        private readonly DbSet<Kitchen> _kitchen;
        #endregion

        #region Constructor
        public KitchenRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _kitchen = dbContext.Set<Kitchen>();
        }


        #endregion
        public async Task<List<Kitchen>> GetEntityListAsync()
        {
            return await _kitchen.ToListAsync();
        }


        public async Task<Kitchen?> GetKitchenByUserId(int userId)
        {
            return await _kitchen.FirstOrDefaultAsync(e => e.Id == userId);
        }

    }
}
