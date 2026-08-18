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
    public class AttendanceRepository : BaseEntityGenericRepositoryAsync<Attendance>, IAttendanceRepository
    {
        #region Fields
        private readonly DbSet<Attendance> _attendance;
        #endregion

        #region Constructor
        public AttendanceRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _attendance = dbContext.Set<Attendance>();
        }


        #endregion
        public async Task<List<Attendance>> GetEntityListAsync()
        {
            return await _attendance.ToListAsync();
        }


    }
}
