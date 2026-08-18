using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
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
    public class InvenotryRepository : BaseEntityGenericRepositoryAsync<Inventory>, IInventoryRepository
    {
        #region Fields
        private readonly DbSet<Inventory> _inventory;
        #endregion

        #region Constructor
        public InvenotryRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _inventory = dbContext.Set<Inventory>();
        }


        public async Task<List<Inventory>> GetEntityListAsync()
        {
            return await _inventory.ToListAsync();
        }

        

        #endregion
    }
}
