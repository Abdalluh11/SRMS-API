using SRMS.Data.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Abstracts
{
    public interface IMainInventoryService
    {
        public Task<string> AddAsync(UserDTOs user, int userId);
    }
}
