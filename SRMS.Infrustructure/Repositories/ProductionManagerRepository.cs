using Microsoft.EntityFrameworkCore;
using SRMS.Data.Entities;
using SRMS.Data.Interfaces;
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
    public class ProductionManagerRepository : BaseEntityGenericRepositoryAsync<ProductionManager>, IProductionManagerRepository
    {
        #region Fields
        private readonly DbSet<ProductionManager> _productionManager;
        #endregion

        #region Constructor
        public ProductionManagerRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _productionManager = dbContext.Set<ProductionManager>();
        }

        #endregion

        #region Handle Functions

        public async Task<List<ProductionManager>> GetEntityListAsync()
        {
            return await _productionManager.ToListAsync();
        }
        public async Task<ProductionManager?> GetProductionManagerByUserId(int userId)
        {
            return await _productionManager.FirstOrDefaultAsync(e => e.Id == userId);
        }
        #endregion
    }
}