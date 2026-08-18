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
    public class PagePermissionRepository : BaseEntityGenericRepositoryAsync<PagePermission>, IPagePermissionRepository
    {
        #region Fields
        private readonly DbSet<PagePermission> _pagePermission;
        #endregion

        #region Constructor
        public PagePermissionRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _pagePermission = dbContext.Set<PagePermission>();
        }


        #endregion
        public async Task<List<PagePermission>> GetEntityListAsync()
        {
            return await _pagePermission.ToListAsync();
        }


    }
}
