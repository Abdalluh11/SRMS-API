using Microsoft.EntityFrameworkCore;
using SRMS.Data.Entities;
using SRMS.Infructructure.Abstracts;
using SRMS.Infrustructure.Context;
using SRMS.Infrustructure.InfrustructureBases;

namespace SRMS.Infructructure.Repositories
{
    public class OrderMenuRepository : GenericRepositoryAsync<OrderMenu>, IOrderMenuRepository
    {
        #region Fields
        private readonly DbSet<OrderMenu> _orderMenu;
        #endregion

        #region Constructor
        public OrderMenuRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _orderMenu = dbContext.Set<OrderMenu>();
        }




        #endregion

        #region Handle Functions
        public async Task<List<OrderMenu>> GetEntityListAsync()
        {
            return await _orderMenu.ToListAsync();
        }

      
        #endregion

    }
}
