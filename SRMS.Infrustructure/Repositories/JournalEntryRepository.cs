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
    public class JournalEntryRepository : BaseEntityGenericRepositoryAsync<JournalEntry> , IJournalEntryRepository
    {
        #region Fields
        private readonly DbSet<JournalEntry> _journalEntry;
        #endregion

        #region Constructor
        public JournalEntryRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _journalEntry = dbContext.Set<JournalEntry>();
        }



        #endregion

        #region Handle Functions
        public async Task<List<JournalEntry>> GetEntityListAsync()
        {
            return await _journalEntry.ToListAsync();
        }
        #endregion
    }
    }
