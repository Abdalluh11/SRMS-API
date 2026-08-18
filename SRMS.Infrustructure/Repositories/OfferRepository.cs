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
    public class OfferRepository : BaseEntityGenericRepositoryAsync<Offer>, IOfferRepository
    {
        #region Fields
        private readonly DbSet<Offer> _offer;
        #endregion

        #region Constructor
        public OfferRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _offer = dbContext.Set<Offer>();
        }



        #endregion
        public async Task<List<Offer>> GetEntityListAsync()
        {
            return await _offer.ToListAsync();
        }


    }
}
