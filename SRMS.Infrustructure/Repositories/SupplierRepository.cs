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
    public class SupplierRepository : BaseEntityGenericRepositoryAsync<Supplier>, ISupplierRepository
    {
        #region Fields
        private readonly DbSet<Supplier>  _supplier;
        #endregion

        #region Constructor
        public SupplierRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _supplier = dbContext.Set<Supplier>();
        }

        public async Task<Supplier?> GetSupplierByUserId(int userId)
        {
            return await _supplier.FirstOrDefaultAsync(e => e.Id == userId);
           
        }

        public async Task<List<Supplier>> GetEntityListAsync()
        {
            return await _supplier.ToListAsync();
        }




        #endregion
    }
}
