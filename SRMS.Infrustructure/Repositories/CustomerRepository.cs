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
    public class CustomerRepository : BaseEntityGenericRepositoryAsync<Customer>, ICustomerRepository
    {
        #region Fields
        private readonly DbSet<Customer> _customer;
        #endregion

        #region Constructor
        public CustomerRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _customer = dbContext.Set<Customer>();
        }

        #endregion

        #region Handle Functions


        public async Task<List<Customer>> GetEntityListAsync()
        {
            return await _customer.ToListAsync();
        }

        public async Task<Customer?> GetCustomerByUserId(int userId)
        {
            return await _customer.FirstOrDefaultAsync(e => e.Id == userId);
        }
        #endregion
    }
}
