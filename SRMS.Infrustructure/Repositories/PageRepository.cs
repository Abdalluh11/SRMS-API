using Microsoft.EntityFrameworkCore;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Abstracts;
using SRMS.Infrustructure.Context;
using SRMS.Infrustructure.InfrustructureBases;

namespace SRMS.Infrustructure.Repositories
{
    public class PageRepository : BaseEntityGenericRepositoryAsync<Page>, IPageRepository
    {
        #region Fields
        private readonly DbSet<Page> _pages;
        #endregion

        #region Constructor
        public PageRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _pages = dbContext.Set<Page>();
        }




        #endregion

        #region Handle Functions


        public async Task<List<Page>> GetEntityListAsync()
        {
            return await _pages.ToListAsync();
        }
        #endregion
    }
}
