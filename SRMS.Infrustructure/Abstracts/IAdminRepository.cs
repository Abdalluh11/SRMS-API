using SRMS.Data.Entities;
using SRMS.Infrustructure.InfrustructureBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Infrustructure.Abstracts
{
    public interface IAdminRepository : IBaseEntityGenericRepositoryAsync<Admin>
    {
        Task<List<Admin>> GetEntityListAsync();
        Task<Admin?> GetAdminByUserId(int userId);
    }
}
