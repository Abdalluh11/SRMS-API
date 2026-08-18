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
    public class FeedbackRepository : BaseEntityGenericRepositoryAsync<Feedback>, IFeedbackRepository
    {
        #region Fields
        private readonly DbSet<Feedback> _feedback;
        #endregion

        #region Constructor
        public FeedbackRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _feedback = dbContext.Set<Feedback>();
        }



        #endregion
        public async Task<List<Feedback>> GetEntityListAsync()
        {
            return await _feedback.ToListAsync();
        }


    }
}
