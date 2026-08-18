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
    public class CookingPatchRepository : BaseEntityGenericRepositoryAsync<CookingPatch>, ICookingPatchRepository
    {
        #region Fields
        private readonly DbSet<CookingPatch> _cookingPatch;
        #endregion

        #region Constructor
        public CookingPatchRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _cookingPatch = dbContext.Set<CookingPatch>();
        }



        #endregion
        public async Task<List<CookingPatch>> GetEntityListAsync()
        {
            return await _cookingPatch.ToListAsync();
        }


    }
}
