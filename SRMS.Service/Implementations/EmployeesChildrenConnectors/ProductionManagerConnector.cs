using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Abstracts;  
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


    // add production Manager 
    /*
    {
  "userName": "ProductionManager1",
  "email": "ProductionManager1@gmail.com",
  "password": "ProductionManager1@",
  "confirmPassword": "ProductionManager1@",
  "userType": "Party",
  "roleName": "Kitchen",
  "partyTypePos": "Employee",
  "firstName":"PartyType1" ,
  "middleName": "Employee1",
  "lastName":"ProductionManager1",
  "phone": "Prty1Emp1Prod_M1",
  "city": "Prty1Emp1Prod_M1",
  "street": "Prty1Emp1Prod_M1",
  "apartmentNumber": "Prty1Emp1Prod_M1",
  "salary": 1000,
  "jobName": "ProductionManager",
  "departmentId": 1012
}

*/


public class ProductionManagerConnector(IProductionManagerRepository productionManagerRepository) : IUserConnector
    {
        private readonly IProductionManagerRepository _productionManagerRepository = productionManagerRepository;

        public async Task<string> AddAsync(UserDTOs user, int userId)
        {
            ProductionManager productionManager = new ProductionManager();
            productionManager.Id = userId;

            // Add Production Manager
            var resultProduction = await _productionManagerRepository.AddAsync(productionManager);  // تم تصحيح الإملاء

            if (resultProduction != null)
            {
                return "Success";
            }

            return "Failed";
        }

        public async Task<string> DeleteAsync(int userId)
        {
            var prodManag = await _productionManagerRepository.GetProductionManagerByUserId(userId);
            if (prodManag != null)
            {
                var resultProductionMang = await _productionManagerRepository.GetByIdAsync(prodManag.Id);
                if (resultProductionMang != null) return "Success";
                return "Failed";
            }
            return "Failed";

        }

       
        public async Task<string> EditAsync(UserDTOs oldUser, UserDTOs newUser)
        {
            var existProductionManage = await _productionManagerRepository.GetProductionManagerByUserId((int)newUser.id!);
            if (existProductionManage == null) return "Failed";
            return "Success";
        }

        public async Task<UserDTOs> GetByIdAsync(int id)
        {
            UserDTOs user = new UserDTOs();
            var productionMange = await _productionManagerRepository.GetProductionManagerByUserId(id);
            user.id = productionMange!.Id;
            return user;
        }

        public Task<List<UserDTOs>> GetListAsync(string type)
        {
            throw new NotImplementedException();
        }
    }
}