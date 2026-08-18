using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Repositories;
using SRMS.Infrustructure.Abstracts;
using SRMS.Service.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Implementations
{

//    {
//  "userName": "InventoryManager1",
//  "email": "InventoryManager1@gmail.com",
//  "password": "InventoryManager1@",
//  "confirmPassword": "InventoryManager1@",
//  "userType": "Party",
//  "roleName": "Inventory Manager",
//  "partyTypePos": "Employee",
//  "firstName":"PartyType3" ,
//  "middleName": "Employee3",
//  "lastName":"InventoryManager1",
//  "phone": "Prty3Emp3Inv_M1",
//  "city": "Prty3Emp3Inv_M1",
//  "street": "Prty3Emp3Inv_M1",
//  "apartmentNumber": "Prty3Emp3Inv_M1",
//  "salary": 500,
//  "jobName": "InventoryManager",
//  "departmentId": 1002
//}
public class InventoryManagerConnector(IInventoryManagerRepository inventoryManagerRepository) : IUserConnector
    {
        private readonly IInventoryManagerRepository _inventoryManagerRepository = inventoryManagerRepository;
        public async Task<string> AddAsync(UserDTOs user, int userId)
        {
            InventoryManager inventoryManager = new InventoryManager();
            inventoryManager.Id = userId;

            var resultInventoryManager = await _inventoryManagerRepository.AddAsync(inventoryManager);
            if (resultInventoryManager != null)
            {
                return "Success";
            }

            return "Failed";
        }

        public async Task<string> DeleteAsync(int userId)
        {
            var inventoryManager = await _inventoryManagerRepository.GetInventoryManagerByUserId(userId);
            if (inventoryManager != null)
            {
                var resultInventory = await _inventoryManagerRepository.GetByIdAsync(inventoryManager.Id);
                if (resultInventory != null) return "Success";
                return "Failed";
            }
            return "Failed";
        
   
        }

     
        public async Task<string> EditAsync(UserDTOs oldUser, UserDTOs newUser)
        {
            var existInvManag = await _inventoryManagerRepository.GetInventoryManagerByUserId((int)newUser.id!);
            if (existInvManag == null) return "Failed";
            return "Success";
        }

        public async Task<UserDTOs> GetByIdAsync(int id)
        {
            UserDTOs user = new UserDTOs();
            var inventMange = await _inventoryManagerRepository.GetInventoryManagerByUserId(id);
            user.id = inventMange!.Id;
            return user;
        }

        public Task<List<UserDTOs>> GetListAsync(string type)
        {
            throw new NotImplementedException();
        }
    }
}
