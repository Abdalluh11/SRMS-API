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
    public class AdminRepository : BaseEntityGenericRepositoryAsync<Admin>, IAdminRepository
    {
        #region Fields
        private readonly DbSet<Admin> _admin;
        #endregion

        #region Constructor
        public AdminRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _admin = dbContext.Set<Admin>();
        }


        public async Task<Admin?> GetAdminByUserId(int userId)
        {
            return await _admin.FirstOrDefaultAsync(e => e.Id == userId);
        }


        #endregion

        #region Handle Functions
        public async Task<List<Admin>> GetEntityListAsync()
        {
            return await _admin.ToListAsync();
        }
        #endregion
    }
}


