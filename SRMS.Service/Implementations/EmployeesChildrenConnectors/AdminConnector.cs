using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Infrustructure.Abstracts;
using SRMS.Service.Abstracts;
using SRMS.Service.Implementations.EmployeesChildrenConnectors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Implementations
{

    /*
    {
  "userName": "Admin1",
  "email": "Admin1@gmail.com",
  "password": "Admin1@",
  "confirmPassword": "Admin1@",
  "userType": "Party",
  "roleName": "Admin",
  "partyTypePos": "Employee",
  "firstName":"PartyType",
  "middleName": "Employee",
  "lastName":"Admin1",
  "phone": "Admin1",
  "city": "Admin1",
  "street": "Admin1",
  "apartmentNumber": "Admin1",
  "salary": 1500,
  "jobName": "Admin",
  "departmentId": 1002
  
}
*/


public class AdminConnector(IAdminRepository adminRepository) : IUserConnector
    {
        private readonly IAdminRepository _adminRepository = adminRepository;

        public async Task<string> AddAsync(UserDTOs user, int userId)
        {
            Admin admin = new Admin();
            admin.Id = userId;

            var resultAdmin = await _adminRepository.AddAsync(admin);
            if (resultAdmin != null)
            {
                return "Success"; 
            }

            return "Failed";
        }

        public async Task<UserDTOs> GetByIdAsync(int id)
        {
            UserDTOs user = new UserDTOs();
            var admin = await _adminRepository.GetAdminByUserId(id);
            user.id = admin!.Id;
            return user;
        }

        public async Task<string> DeleteAsync(int userId)
        {
            var admin = await _adminRepository.GetAdminByUserId(userId);
            if (admin != null) {
                var resultAdmin = await _adminRepository.GetByIdAsync(admin.Id);
                if (resultAdmin != null) return "Success";
                return "Failed";
                    }
            return "Failed";
        }

        

       
        public async Task<string> EditAsync(UserDTOs oldUser, UserDTOs newUser)
        {
            return "Success";
        }

        
        public Task<List<UserDTOs>> GetListAsync(string type)
        {
            throw new NotImplementedException();
        }
    }
}