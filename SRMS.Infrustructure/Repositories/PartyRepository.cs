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
    public class PartyRepository : BaseEntityGenericRepositoryAsync<Party>, IPartyRepository
    {
        #region Fields
        private readonly DbSet<Party> _party;
        #endregion

        #region Constructor
        public PartyRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _party = dbContext.Set<Party>();
        }

        #endregion

        #region Handle Functions
        public async Task<List<Party>> GetEntityListAsync()
        {
            return await _party.ToListAsync();
        }

        public async Task<Party?> GetPartyByUserId(int userId)
        {
            return await _party.FirstOrDefaultAsync(e => e.Id == userId);
        }
        #endregion
    }
}
