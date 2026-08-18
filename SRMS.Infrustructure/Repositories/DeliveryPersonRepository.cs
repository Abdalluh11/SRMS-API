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
    public class DeliveryPersonRepository : BaseEntityGenericRepositoryAsync<DeliveryPerson>, IDeliveryPersonRepository
    {
        #region Fields
        private readonly DbSet<DeliveryPerson> _deliveryPerson;
        #endregion

        #region Constructor
        public DeliveryPersonRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _deliveryPerson = dbContext.Set<DeliveryPerson>();
        }

       
        public async Task<List<DeliveryPerson>> GetEntityListAsync()
        {
            return await _deliveryPerson.ToListAsync();
        }

        public async Task<DeliveryPerson?> GetDeliveryPersonByUserId(int userId)
        {
            return await _deliveryPerson.FirstOrDefaultAsync(e => e.Id == userId);
        }

        #endregion
    }
}
