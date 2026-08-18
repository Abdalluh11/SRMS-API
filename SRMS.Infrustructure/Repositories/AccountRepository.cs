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
    public class AccountRepository : BaseEntityGenericRepositoryAsync<Account>, IAccountRepository
    {
        #region Fields
        private readonly DbSet<Account> _account;
        #endregion

        #region Constructor
        public AccountRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _account = dbContext.Set<Account>();
        }

       

        #endregion
        public async Task<List<Account>> GetEntityListAsync()
        {
            return await _account.ToListAsync();
        }


    }

}
