using SRMS.Data.Entities;
using SRMS.Infrustructure.InfrustructureBases;
using SRMS.Infrustructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Infrustructure.Abstracts
{
    public interface IGroupRepository : IBaseEntityGenericRepositoryAsync<Group>
    {
        Task<List<Group>> GetEntityListAsync();
    }

  
}
