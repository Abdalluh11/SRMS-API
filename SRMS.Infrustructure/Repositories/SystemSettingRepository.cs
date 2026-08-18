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
    public class SystemSettingRepository : BaseEntityGenericRepositoryAsync<SystemSetting>, ISystemSettingRepository
    {
        #region Fields
        private readonly DbSet<SystemSetting> _systemSetting;
        #endregion

        #region Constructor
        public SystemSettingRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _systemSetting = dbContext.Set<SystemSetting>();
        }


        #endregion
        public async Task<List<SystemSetting>> GetEntityListAsync()
        {
            return await _systemSetting.ToListAsync();
        }


    }
}
