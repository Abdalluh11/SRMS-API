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
    public class OrderPayViaRepository : BaseEntityGenericRepositoryAsync<OrderPayVia>, IOrderPayViaRepository
    {
        #region Fields
        private readonly DbSet<OrderPayVia> _orderPayVia;
        #endregion

        #region Constructor
        public OrderPayViaRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _orderPayVia = dbContext.Set<OrderPayVia>();
        }


        public async Task<List<OrderPayVia>> GetEntityListAsync()
        {
            return await _orderPayVia.ToListAsync();
        }



        #endregion
    }
}
