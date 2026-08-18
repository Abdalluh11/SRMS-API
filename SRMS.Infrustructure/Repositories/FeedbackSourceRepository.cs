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
    public class FeedbackSourceRepository : BaseEntityGenericRepositoryAsync<FeedbackSource>, IFeedbackSourceRepository
    {
        #region Fields
        private readonly DbSet<FeedbackSource> _feedbackSource;
        #endregion

        #region Constructor
        public FeedbackSourceRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _feedbackSource = dbContext.Set<FeedbackSource>();
        }

        #endregion

        #region Handle Functions
        public async Task<List<FeedbackSource>> GetEntityListAsync()
        {
            return await _feedbackSource.ToListAsync();
        }
        #endregion
    }
}
