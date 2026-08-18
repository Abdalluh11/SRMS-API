using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Abstracts;  // تم تصحيح الإملاء إلى Infrastructure
using SRMS.Infrustructure.Repositories;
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
  "userName": "OtherEmployee1",
  "email": "OtherEmployee1@gmail.com",
  "password": "OtherEmployee1@",
  "confirmPassword": "OtherEmployee1@",
  "userType": "Party",
  "roleName": "Other Employee",
  "partyTypePos": "Employee",
  "firstName":"PartyType2" ,
  "middleName": "Employee2",
  "lastName":"OtherEmployee1",
  "phone": "Prty2Emp2OtherEmp1",
  "city": "Prty2Emp2OtherEmp1",
  "street": "Prty2Emp2OtherEmp1",
  "apartmentNumber": "Prty2Emp2OtherEmp1",
  "salary": 1000,
  "jobName": "Other Employee",
  "departmentId": 1003
}

    */


public class OtherEmployeeConnector(IOtherEmployeeRepository otherEmployeeRepository) : IUserConnector
    {
        private readonly IOtherEmployeeRepository _otherEmployeeRepository = otherEmployeeRepository;

        public async Task<string> AddAsync(UserDTOs user, int userId)
        {
            OtherEmployee otherEmployee = new OtherEmployee();
            otherEmployee.Id = userId;

            var result = await _otherEmployeeRepository.AddAsync(otherEmployee);
            if (result == null) return "Failed";

            return "Success";  
           
        }

        public async Task<string> DeleteAsync(int userId)
        {
          
            var otherEmp = await _otherEmployeeRepository.GetOtherEmployeeByUserId(userId);
            if (otherEmp != null)
            {
                var resultOtherEmp = await _otherEmployeeRepository.GetByIdAsync(otherEmp.Id);
                if (resultOtherEmp != null) return "Success";
                return "Failed";
            }
            return "Failed";


        
        }


        public async Task<string> EditAsync(UserDTOs oldUser, UserDTOs newUser)
        {
            var existOtherEmployee = await _otherEmployeeRepository.GetOtherEmployeeByUserId((int)newUser.id!);
            if (existOtherEmployee == null) return "Failed";
            return "Success";
        }

        public async Task<UserDTOs> GetByIdAsync(int id)
        {
            UserDTOs user = new UserDTOs();
            var otherEmp = await _otherEmployeeRepository.GetOtherEmployeeByUserId(id);
            user.id = otherEmp!.Id;
            return user;
        }

        public Task<List<UserDTOs>> GetListAsync(string type)
        {
            throw new NotImplementedException();
        }
    }
}