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
    public class CostRepository : BaseEntityGenericRepositoryAsync<Cost>, ICostRepository
    {
        #region Fields
        private readonly DbSet<Cost> _cost;
        #endregion

        #region Constructor
        public CostRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _cost = dbContext.Set<Cost>();
        }



        #endregion
        public async Task<List<Cost>> GetEntityListAsync()
        {
            return await _cost.ToListAsync();
        }

    }
    }
