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
    public class NotificationRepository : BaseEntityGenericRepositoryAsync<Notification>, INotificationRepository
    {
        #region Fields
        private readonly DbSet<Notification> _notification;
        #endregion

        #region Constructor
        public NotificationRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _notification = dbContext.Set<Notification>();
        }



        #endregion
        public async Task<List<Notification>> GetEntityListAsync()
        {
            return await _notification.ToListAsync();
        }


    }
}
