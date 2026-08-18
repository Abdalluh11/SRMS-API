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
    public class KitchenDepartmentRepository : BaseEntityGenericRepositoryAsync<KitchenDepartment>, IKitchenDepartmentRepository
    {
        #region Fields
        private readonly DbSet<KitchenDepartment> _kitchenDepartment;
        #endregion

        #region Constructor
        public KitchenDepartmentRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _kitchenDepartment = dbContext.Set<KitchenDepartment>();
        }

        #endregion

        #region Handle Functions
        public async Task<List<KitchenDepartment>> GetEntityListAsync()
        {
            return await _kitchenDepartment.ToListAsync();
        }

        public async Task<KitchenDepartment?> GetKitchenDepartmentByUserId(int userId)
        {
            return await _kitchenDepartment.FirstOrDefaultAsync(e => e.Id == userId);
        }
        #endregion
    }
}
