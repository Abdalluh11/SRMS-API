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
    public class DataRestaurantRepository : BaseEntityGenericRepositoryAsync<DataRestaurant>, IDataRestaurantRepository
    {
        #region Fields
        private readonly DbSet<DataRestaurant> _dataRestaurant;
        #endregion

        #region Constructor
        public DataRestaurantRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _dataRestaurant = dbContext.Set<DataRestaurant>();
        }



        #endregion
        public async Task<List<DataRestaurant>> GetEntityListAsync()
        {
            return await _dataRestaurant.ToListAsync();
        }


    }
}
