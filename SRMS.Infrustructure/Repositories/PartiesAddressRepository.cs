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
    public class PartiesAddressRepository : BaseEntityGenericRepositoryAsync<PartiesAddress>, IPartiesAddressRepository
    {
        #region Fields
        private readonly DbSet<PartiesAddress> _partiesAddress;
        #endregion

        #region Constructor
        public PartiesAddressRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _partiesAddress = dbContext.Set<PartiesAddress>();
        }

        #endregion

        #region Handle Functions


        public async Task<PartiesAddress?> GetByPartyId(int id)
        {
            return await _partiesAddress.FirstOrDefaultAsync(e => e.PartyId == id);
        }
        public async Task<List<PartiesAddress>> GetEntityListAsync()
        {
            return await _partiesAddress.ToListAsync();
        }
        #endregion
    }
}
