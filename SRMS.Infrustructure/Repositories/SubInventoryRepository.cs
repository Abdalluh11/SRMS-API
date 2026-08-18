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
    public class SubInventoryRepository : BaseEntityGenericRepositoryAsync<SubInventory>, ISubInventoryRepository
    {
        #region Fields
        private readonly DbSet<SubInventory> _subInventory;
        #endregion

        #region Constructor
        public SubInventoryRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _subInventory = dbContext.Set<SubInventory>();
        }


        #endregion
        public async Task<List<SubInventory>> GetEntityListAsync()
        {
            return await _subInventory.ToListAsync();
        }


    }
}
