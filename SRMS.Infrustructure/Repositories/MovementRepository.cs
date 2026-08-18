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
    public class MovementRepository : BaseEntityGenericRepositoryAsync<Movement>, IMovementRepository
    {
        #region Fields
        private readonly DbSet<Movement> _movement;
        #endregion

        #region Constructor
        public MovementRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _movement = dbContext.Set<Movement>();
        }



        #endregion
        public async Task<List<Movement>> GetEntityListAsync()
        {
            return await _movement.ToListAsync();
        }


    }
}
