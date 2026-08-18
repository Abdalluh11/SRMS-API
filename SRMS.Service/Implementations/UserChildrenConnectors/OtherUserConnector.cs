using SRMS.Data.DTOs;
using SRMS.Service.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Implementations.UserChildrenConnectors
{
    public class OtherUserConnector: IUserConnector
    {
        public OtherUserConnector() { }
        public async Task<string> AddAsync(UserDTOs user, int userId)
        {
            return "Success";
        }

        public async Task<string> DeleteAsync(int userId)
        {
            return "Success";
        }

        public Task<string> EditAsync(UserDTOs user)
        {
            throw new NotImplementedException();
        }

        public async Task<string> EditAsync(UserDTOs oldUser, UserDTOs newUser)
        {
            return "Success";
        }

        public async Task<UserDTOs> GetByIdAsync(int id)
        {
            UserDTOs user = new UserDTOs();
            user.id = id;
            return user;
        }

        public Task<List<UserDTOs>> GetListAsync(string type)
        {
            throw new NotImplementedException();
        }
    }
}
