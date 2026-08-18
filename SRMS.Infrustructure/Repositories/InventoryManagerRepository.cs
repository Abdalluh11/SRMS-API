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
    public class InventoryManagerRepository : BaseEntityGenericRepositoryAsync<InventoryManager>, IInventoryManagerRepository
    {
        #region Fields
        private readonly DbSet<InventoryManager> _inventoryManager;
        #endregion

        #region Constructor
        public InventoryManagerRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _inventoryManager = dbContext.Set<InventoryManager>();
        }

        public async Task<List<InventoryManager>> GetEntityListAsync()
        {
            return await _inventoryManager.ToListAsync();
        }


        public async Task<InventoryManager?> GetInventoryManagerByUserId(int userId)
        {
            return await _inventoryManager.FirstOrDefaultAsync(e => e.Id == userId);
        }




        #endregion
    }
}
