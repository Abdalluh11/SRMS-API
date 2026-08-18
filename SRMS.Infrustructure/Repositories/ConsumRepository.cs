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
    public class ConsumRepository : BaseEntityGenericRepositoryAsync<Consum>, IConsumRepository
    {
        #region Fields
        private readonly DbSet<Consum> _consum;
        #endregion

        #region Constructor
        public ConsumRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _consum = dbContext.Set<Consum>();
        }



        #endregion

        #region Handle Functions
        public async Task<List<Consum>> GetEntityListAsync()
        {
            return await _consum.ToListAsync();
        }
        #endregion
    }
}
