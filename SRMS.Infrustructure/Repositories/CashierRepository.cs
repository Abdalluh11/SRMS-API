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
    public class CashierRepository : BaseEntityGenericRepositoryAsync<Cashier>, ICashierRepository
    {
        #region Fields
        private readonly DbSet<Cashier> _cashier;
        #endregion

        #region Constructor
        public CashierRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _cashier = dbContext.Set<Cashier>();
        }

        public async Task<List<Cashier>> GetEntityListAsync()
        {
            return await _cashier.ToListAsync();
        }


        public async Task<Cashier?> GetCashierByUserId(int userId)
        {
            return await _cashier.FirstOrDefaultAsync(e => e.Id == userId);
        }
        #endregion

    }
}