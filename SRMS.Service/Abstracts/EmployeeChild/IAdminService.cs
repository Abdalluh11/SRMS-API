using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Abstracts
{
    public interface IAdminService : IEmployeeService
    {
        public Task<string> AddAsync(UserDTOs user);
    }
}
