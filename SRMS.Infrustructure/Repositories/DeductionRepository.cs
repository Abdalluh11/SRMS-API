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
    public class DeductionRepository : BaseEntityGenericRepositoryAsync<Deduction>, IDeductionRepository
    {
        #region Fields
        private readonly DbSet<Deduction> _deduction;
        #endregion

        #region Constructor
        public DeductionRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _deduction = dbContext.Set<Deduction>();
        }



        #endregion
        public async Task<List<Deduction>> GetEntityListAsync()
        {
            return await _deduction.ToListAsync();
        }


    }
}
