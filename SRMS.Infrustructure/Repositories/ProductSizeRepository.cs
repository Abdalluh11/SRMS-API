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
    public class ProductSizeRepository : BaseEntityGenericRepositoryAsync<ProductSize>, IProductSizeRepository
    {
        #region Fields
        private readonly DbSet<ProductSize> _productSize;
        #endregion

        #region Constructor
        public ProductSizeRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _productSize = dbContext.Set<ProductSize>();
        }

        #endregion

        #region Handle Functions



        public async Task<List<ProductSize>> GetEntityListAsync()
        {
            return await _productSize.ToListAsync();
        }
        #endregion
    }
}
