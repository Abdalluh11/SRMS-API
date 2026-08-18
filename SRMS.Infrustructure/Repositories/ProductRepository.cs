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
    public class ProductRepository : BaseEntityGenericRepositoryAsync<Product>, IProductRepository
    {
        #region Fields
        private readonly DbSet<Product> _product;
        #endregion

        #region Constructor
        public ProductRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _product = dbContext.Set<Product>();
        }


        #endregion
        public async Task<List<Product>> GetEntityListAsync()
        {
            return await _product.ToListAsync();
        }


    }
}
