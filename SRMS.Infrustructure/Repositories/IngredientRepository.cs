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
    public class IngredientRepository : BaseEntityGenericRepositoryAsync<Ingredient>, IIngredientRepository
    {
        #region Fields
        private readonly DbSet<Ingredient> _ingredient;
        #endregion

        #region Constructor
        public IngredientRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _ingredient = dbContext.Set<Ingredient>();
        }



        #endregion
        public async Task<List<Ingredient>> GetEntityListAsync()
        {
            return await _ingredient.ToListAsync();
        }


    }
}
