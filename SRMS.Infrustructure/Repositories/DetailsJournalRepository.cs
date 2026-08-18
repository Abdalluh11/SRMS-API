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
    public class DetailsJournalRepository : BaseEntityGenericRepositoryAsync<DetailsJournal>, IDetailsJournalRepository
    {
        #region Fields
        private readonly DbSet<DetailsJournal> _detailsJournal;
        #endregion

        #region Constructor
        public DetailsJournalRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _detailsJournal = dbContext.Set<DetailsJournal>();
        }



        #endregion
        public async Task<List<DetailsJournal>> GetEntityListAsync()
        {
            return await _detailsJournal.ToListAsync();
        }


    }
}
