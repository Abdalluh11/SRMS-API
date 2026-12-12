using SRMS.Data.Entities;
using SRMS.Infrustructure.InfrustructureBases;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Infrustructure.Abstracts
{
    public interface IDepartmentEmployeeRepository : IBaseEntityGenericRepositoryAsync<DepartmentEmployee>
    {
        Task<List<DepartmentEmployee>> GetEntityListAsync();
        Task<IDbContextTransaction> BeginSerializableTransactionAsync();
    }
   
}
