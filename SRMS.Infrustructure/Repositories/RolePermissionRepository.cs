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
    public class RolePermissionRepository : BaseEntityGenericRepositoryAsync<RolePermission>, IRolePermissionRepository
    {
        #region Fields
        private readonly DbSet<RolePermission> _rolePermission;
        #endregion

        #region Constructor
        public RolePermissionRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _rolePermission = dbContext.Set<RolePermission>();
        }

        #endregion

        #region Handle Functions


        public async Task<List<RolePermission>> GetEntityListAsync()
        {
            return await _rolePermission.ToListAsync();
        }
        #endregion
    }
}
