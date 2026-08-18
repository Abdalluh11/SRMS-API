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
    public class BonusEmployeeRepository : BaseEntityGenericRepositoryAsync<BonusEmployee>, IBonusEmployeeRepository
    {
        #region Fields
        private readonly DbSet<BonusEmployee> _bonusEmployee;
        #endregion

        #region Constructor
        public BonusEmployeeRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _bonusEmployee = dbContext.Set<BonusEmployee>();
        }



        #endregion
        public async Task<List<BonusEmployee>> GetEntityListAsync()
        {
            return await _bonusEmployee.ToListAsync();
        }

    }
    }
