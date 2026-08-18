using SRMS.Data.Entities;
using SRMS.Infrustructure.InfrustructureBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Infrustructure.Abstracts
{
    public interface IKitchenDepartmentRepository : IBaseEntityGenericRepositoryAsync<KitchenDepartment>
    {
        Task<List<KitchenDepartment>> GetEntityListAsync();
        Task<KitchenDepartment?> GetKitchenDepartmentByUserId(int userId);
    }
}
