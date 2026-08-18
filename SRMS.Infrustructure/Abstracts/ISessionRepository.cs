using Microsoft.AspNetCore.Http;
using SRMS.Data.Entities;
using SRMS.Infrustructure.InfrustructureBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Infrustructure.Abstracts
{
    public interface ISessionRepository : IBaseEntityGenericRepositoryAsync<Session>
    {
        Task<List<Session>> GetEntityListAsync();
        Task<Session?> GetSessionByUserId(int userId);
    }
}
