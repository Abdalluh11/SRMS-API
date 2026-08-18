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
    public class RoleCreatGroupPageRepository : BaseEntityGenericRepositoryAsync<RoleCreatGroupPage>, IRoleCreatGroupPageRepository
    {
        #region Fields
        private readonly DbSet<RoleCreatGroupPage> _roleCreatGroupPages;
        #endregion

        #region Constructor
        public RoleCreatGroupPageRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _roleCreatGroupPages = dbContext.Set<RoleCreatGroupPage>();
        }

        #endregion

        #region Handle Functions


        public async Task<List<RoleCreatGroupPage>> GetEntityListAsync()
        {
            return await _roleCreatGroupPages.ToListAsync();
        }
        #endregion
    }
}
