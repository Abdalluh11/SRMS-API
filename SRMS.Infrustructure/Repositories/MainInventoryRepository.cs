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
    public class MainInventoryRepository : BaseEntityGenericRepositoryAsync<MainInventory>, IMainInventoryRepository
    {
        #region Fields
        private readonly DbSet<MainInventory> _mainIventory;
        #endregion

        #region Constructor
        public MainInventoryRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _mainIventory = dbContext.Set<MainInventory>();
        }




        #endregion

        #region Handle Functions
        public async Task<List<MainInventory>> GetEntityListAsync()
        {
            return await _mainIventory.ToListAsync();
        }
        #endregion
    }
}
