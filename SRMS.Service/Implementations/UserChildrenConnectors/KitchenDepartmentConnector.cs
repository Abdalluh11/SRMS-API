using Microsoft.Extensions.Configuration.UserSecrets;
using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Data.Interfaces;
using SRMS.Infrustructure.Abstracts;
using SRMS.Infrustructure.Repositories;
using SRMS.Service.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Implementations
{
    /*
   {
  "userName": "KitchenDepartment1",
  "email": "KitchenDepartment1@gmail.com",
  "password": "KitchenDepartment1@",
  "confirmPassword": "KitchenDepartment1@",
  "userType": "KitchenDepartment",
 
  "name": "Juice Department",
   "roleId": 1014,
  
  "kitchenId": 1033
 
}

    {
  "userName": "AppetizzersDepartment1",
  "email": "AppetizzersDepartment@gmail.com",
  "password": "AppetizzersDepartment1@",
  "confirmPassword": "AppetizzersDepartment1@",
  "userType": "KitchenDepartment",
 
  "name": "Appetizzers Department",
   "roleId": 1014,
  
  "kitchenId": 1033
 
}



    {
  "userName": "FastFoodDepartment1",
  "email": "FastFoodDepartment1@gmail.com",
  "password": "FastFoodDepartment1@",
  "confirmPassword": "FastFoodDepartment1@",
  "userType": "KitchenDepartment",
  
  "name": "Fast Food Department",
  "roleId": 1014,
  "kitchenId": 1033
 
}

    {
  "userName": "MainDishesDepartment1",
  "email": "MainDishesDepartment1@gmail.com",
  "password": "MainDishesDepartment1@",
  "confirmPassword": "MainDishesDepartment1@",
  "userType": "KitchenDepartment",
  "name": "Main Dishes Department",
  "roleId": 1014,
  "kitchenId": 1033
 
}
     */
    public class KitchenDepartmentConnector(IKitchenDepartmentRepository kitchenDepartmentRepository,
                                            IInventoryRepository inventoryRepository,
                                            IAccountRepository accountRepository,
                                            ISubInventoryRepository subInventoryRepository) : IUserConnector
    {
        private readonly IKitchenDepartmentRepository _kitchenDepartmentRepository = kitchenDepartmentRepository;
        private readonly IInventoryRepository _inventoryRepository = inventoryRepository;
        private readonly ISubInventoryRepository _subInventoryRepository = subInventoryRepository;
        private readonly IAccountRepository _accountRepository = accountRepository;

        public async Task<string> AddAsync(UserDTOs user, int userId)
        {
            if (user.UserType == "KitchenDepartment")
            {
                KitchenDepartment kitchenDept = new KitchenDepartment();
                kitchenDept.Id = userId;

                #region Create Account for inventory
                Account account = new Account
                {
                    ParentAccountId = null,
                    Balance = 0,
                    Name = "Kitchen Department Inventory" + userId,
                    Type = "Sub"
                };

                var result = await _accountRepository.AddAsync(account);
                if (result == null) return "Failed";
                #endregion

                #region Create Inventory
                Inventory inventory = new Inventory
                {
                    Name = "Sub Inventory" + userId,
                    Location = " ",
                    Type = "Sub",
                    AccountId = result.Id
                };

                var resultInventory = await _inventoryRepository.AddAsync(inventory);
                if (resultInventory == null) return "Faild";
                #endregion

                #region Create Sub Inventory
                SubInventory subInventory = new SubInventory
                {
                   Id = resultInventory.Id
                };
                var resultSubInventory = await _subInventoryRepository.AddAsync(subInventory);
                if (resultSubInventory == null) return "Faild";
                #endregion

                kitchenDept.SubInventoryId = subInventory.Id;
                kitchenDept.Name = user.Name ?? " ";

                if (user.KitchenId == null) return "Faild";
                kitchenDept.KitchenId = (int)user.KitchenId;
             
                var resultKitchenDept = await _kitchenDepartmentRepository.AddAsync(kitchenDept);
                if (resultKitchenDept != null)
                {
                    return "Success";  
                }
            }

            return "Faild";
        }

        public async Task<string> DeleteAsync(int userId)
        {
            var kitchenDeaprtment = await _kitchenDepartmentRepository.GetKitchenDepartmentByUserId(userId);
            if (kitchenDeaprtment == null) return "Failed";
            var trans = _kitchenDepartmentRepository.BeginTransaction();
            try
            {
                await _kitchenDepartmentRepository.DeleteByIdAsync(kitchenDeaprtment!.Id);
                await trans.CommitAsync();
                return "Success";
            }
            catch (Exception)
            {
                await trans.RollbackAsync();
                return "Failed";
            }
        }

        public async Task<string> EditAsync(UserDTOs oldUser, UserDTOs newUser)
        {
            var kitchenDepartment = await _kitchenDepartmentRepository.GetKitchenDepartmentByUserId((int)oldUser.id!);
            if (kitchenDepartment == null) return "Failed";

            kitchenDepartment.KitchenId = (int)newUser.KitchenId!;
            kitchenDepartment.Name = newUser.Name ?? kitchenDepartment.Name;
                  
            var result = _kitchenDepartmentRepository.UpdateAsync(kitchenDepartment);
            if (result == null) return "Failed";
            return "Success";
        }

        public async Task<UserDTOs> GetByIdAsync(int id)
        {
            UserDTOs user = new UserDTOs();
            user.id = id;
            var kitchenDepartment = await _kitchenDepartmentRepository.GetKitchenDepartmentByUserId(id);
            user.Name = kitchenDepartment!.Name;
            user.KitchenId = kitchenDepartment!.KitchenId;
            return user;
        }

        public Task<List<UserDTOs>> GetListAsync(string type)
        {
            throw new NotImplementedException();
        }
    }
}