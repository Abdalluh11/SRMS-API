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
    public class RFIDTagRepository : BaseEntityGenericRepositoryAsync<RFIDTag>, IRFIDTagRepository
    {
        #region Fields
        private readonly DbSet<RFIDTag> _rfidTag;
        #endregion

        #region Constructor
        public RFIDTagRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _rfidTag = dbContext.Set<RFIDTag>();
        }


        #endregion
        public async Task<List<RFIDTag>> GetEntityListAsync()
        {
            return await _rfidTag.ToListAsync();
        }


    }
}
