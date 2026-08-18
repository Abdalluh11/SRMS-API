using Microsoft.EntityFrameworkCore;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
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
    public class PartiesPhoneRepository : BaseEntityGenericRepositoryAsync<PartiesPhone>, IPartiesPhoneRepository
    {
        #region Fields
        private readonly DbSet<PartiesPhone> _partiesPhone;
        #endregion

        #region Constructor
        public PartiesPhoneRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _partiesPhone = dbContext.Set<PartiesPhone>();
        }



        #endregion

        #region Handle Functions

        public async Task<PartiesPhone?> GetByPartyId(int id)
        {
            return await _partiesPhone.FirstOrDefaultAsync(e => e.PartyId == id);
        }



        public async Task<List<PartiesPhone>> GetEntityListAsync()
        {
            return await _partiesPhone.ToListAsync();
        }
        #endregion
    }
}
