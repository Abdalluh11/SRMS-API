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
    public class PurchaseInvoiceRepository : BaseEntityGenericRepositoryAsync<PurchaseInvoice>, IPurchaseInvoiceRepository
    {
        #region Fields
        private readonly DbSet<PurchaseInvoice> _purchaseInvoice;
        #endregion

        #region Constructor
        public PurchaseInvoiceRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _purchaseInvoice = dbContext.Set<PurchaseInvoice>();
        }



        #endregion
        public async Task<List<PurchaseInvoice>> GetEntityListAsync()
        {
            return await _purchaseInvoice.ToListAsync();
        }


    }
}
