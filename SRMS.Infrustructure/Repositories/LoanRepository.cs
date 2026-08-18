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
    public class LoanRepository : BaseEntityGenericRepositoryAsync<Loan>, ILoanRepository
    {
        #region Fields
        private readonly DbSet<Loan> _loan;
        #endregion

        #region Constructor
        public LoanRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _loan = dbContext.Set<Loan>();
        }



        #endregion
        public async Task<List<Loan>> GetEntityListAsync()
        {
            return await _loan.ToListAsync();
        }


    }
}
