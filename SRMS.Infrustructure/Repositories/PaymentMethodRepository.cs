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
    public class PaymentMethodRepository : BaseEntityGenericRepositoryAsync<PaymentMethod>, IPaymentMethodRepository
    {
        #region Fields
        private readonly DbSet<PaymentMethod> _paymentMethod;
        #endregion

        #region Constructor
        public PaymentMethodRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _paymentMethod = dbContext.Set<PaymentMethod>();
        }


        #endregion
        public async Task<List<PaymentMethod>> GetEntityListAsync()
        {
            return await _paymentMethod.ToListAsync();
        }


    }
}