using SRMS.Data.Entities;
using SRMS.Data.Interfaces;
using SRMS.Infrustructure.InfrustructureBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Infrustructure.Abstracts { 
    public interface IPartyRepository : IBaseEntityGenericRepositoryAsync<Party>
    {
        Task<List<Party>> GetEntityListAsync();
       Task<Party?> GetPartyByUserId(int userId);
    }
}
