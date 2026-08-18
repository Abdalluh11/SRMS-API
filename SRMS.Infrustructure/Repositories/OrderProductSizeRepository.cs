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
    public class OrderProductSizeRepository : BaseEntityGenericRepositoryAsync<OrderProductsize>, IOrderProductSizeRepository
    {
        #region Fields
        private readonly DbSet<OrderProductsize> _orderProductsize;
        #endregion

        #region Constructor
        public OrderProductSizeRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _orderProductsize = dbContext.Set<OrderProductsize>();
        }

        #endregion

        #region Handle Functions



        public async Task<List<OrderProductsize>> GetEntityListAsync()
        {
            return await _orderProductsize.ToListAsync();
        }
        #endregion
    }

}
