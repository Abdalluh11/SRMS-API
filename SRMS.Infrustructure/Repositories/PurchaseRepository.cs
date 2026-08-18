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
    public class PurchaseRepository : BaseEntityGenericRepositoryAsync<Purchase>, IPurchaseRepository
    {
        #region Fields
        private readonly DbSet<Purchase> _purchase;
        #endregion

        #region Constructor
        public PurchaseRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _purchase = dbContext.Set<Purchase>();
        }


        #endregion
        public async Task<List<Purchase>> GetEntityListAsync()
        {
            return await _purchase.ToListAsync();
        }


    }
}
