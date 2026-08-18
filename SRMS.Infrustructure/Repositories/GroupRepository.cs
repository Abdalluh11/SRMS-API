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
    public class GroupRepository : BaseEntityGenericRepositoryAsync<Group>, IGroupRepository
    {
        #region Fields
        private readonly DbSet<Group> _group;
        #endregion

        #region Constructor
        public GroupRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _group = dbContext.Set<Group>();
        }



        #endregion
        public async Task<List<Group>> GetEntityListAsync()
        {
            return await _group.ToListAsync();
        }


    }
}
