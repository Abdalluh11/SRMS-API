using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Abstracts
{
    public interface IUserConnector
    {
        public Task<string> AddAsync(UserDTOs user, int userId);
        public Task<string> EditAsync(UserDTOs oldUser, UserDTOs newUser);
        public Task<string> DeleteAsync(int userId);
        Task<List<UserDTOs>> GetListAsync(string type);

       public Task<UserDTOs> GetByIdAsync(int id);
    }
}
