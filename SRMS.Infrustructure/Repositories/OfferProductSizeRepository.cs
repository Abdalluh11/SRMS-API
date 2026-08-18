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
    public class OfferProductSizeRepository : BaseEntityGenericRepositoryAsync<OfferProductSize>, IOfferProductSizeRepository
    {
        #region Fields
        private readonly DbSet<OfferProductSize> _offerProductSize;
        #endregion

        #region Constructor
        public OfferProductSizeRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _offerProductSize = dbContext.Set<OfferProductSize>();
        }

        #endregion

        #region Handle Functions
        public async Task<List<OfferProductSize>> GetEntityListAsync()
        {
            return await _offerProductSize.ToListAsync();
        }
        #endregion
    }
}
