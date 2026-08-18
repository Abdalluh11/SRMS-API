using SRMS.Data.DTOs;
using SRMS.Data.Entities.Identity;

namespace SRMS.Service.Abstracts
{
    public interface IApplicationUserService
    {
        public Task<string> AddAsync(UserDTOs user);
        public Task<string> EditAsync(UserDTOs user);
        public Task<string> DeleteAsync(int userId);
        Task<List<UserDTOs>> GetListAsync(string type);

    }
}
