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
    public class SessionRepository : BaseEntityGenericRepositoryAsync<Session>, ISessionRepository
    {
        #region Fields
        private readonly DbSet<Session> _session;
        #endregion

        #region Constructor
        public SessionRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _session = dbContext.Set<Session>();
        }


        #endregion
     

        public async Task<List<Session>> GetEntityListAsync()
        {
            return await _session.ToListAsync();
        }

        public async Task<Session?> GetSessionByUserId(int userId)
        {
            return await _session.FirstOrDefaultAsync(e => e.Id == userId);
        }
    }
}
