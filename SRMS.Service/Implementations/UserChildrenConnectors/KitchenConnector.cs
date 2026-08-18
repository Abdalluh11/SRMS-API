using Microsoft.AspNetCore.Identity;
using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Data.Interfaces;
using SRMS.Infrustructure.Abstracts;
using SRMS.Infrustructure.Repositories;
using SRMS.Service.Abstracts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Implementations
{

    /*
    {
  "userName": "Kitchen1",
  "email": "Kitchen1@gmail.com",
  "password": "Kitchen1@",
  "confirmPassword": "Kitchen1@",
  "userType": "Kitchen",
  "roleName": "Kitchen",
  "manageId": 3,
  "description": "Kitchen of Manager 3"

 
}
     */
    public class KitchenConnector(IInventoryRepository inventoryRepository,
                                      IAccountRepository accountRepository,
                                      IKitchenRepository kitchenRepository,
                                      ISubInventoryRepository subInventoryRepository) : IUserConnector
    {
        private readonly IInventoryRepository _inventoryRepository = inventoryRepository;
        private readonly IAccountRepository _accountRepository = accountRepository;
        private readonly ISubInventoryRepository _subInventoryRepository = subInventoryRepository;
        private readonly IKitchenRepository _kitchenRepository = kitchenRepository;

        public async Task<string> AddAsync(UserDTOs user, int userId)
        {

            if (user.UserType == "Kitchen")
            {
                Kitchen kitchen = new Kitchen();
                kitchen.Id = userId;

                #region Create Account for inventory
                Account account = new Account
                {
                    ParentAccountId = null,
                    Balance = 0,
                    Name = "Sub Inventory" + userId,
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
                if (resultInventory == null) return "Failed";
                #endregion

                #region Create Sub Inventory
                SubInventory subInventory = new SubInventory
                {
                    Id = resultInventory.Id
                };
                var resultSubInventory = await _subInventoryRepository.AddAsync(subInventory);
                if (resultSubInventory == null) return "Failed";
                #endregion

                kitchen.SubInventoryId = resultSubInventory.Id;
                if (user.ManageId == null) user.ManageId = 1;
                kitchen.ManageId = (int)user.ManageId;
                kitchen.Description = user.Description ?? " ";

                var resultKitchen = await _kitchenRepository.AddAsync(kitchen);
                if (resultKitchen != null)
                {
                    return "Success";  
                }
            }

            return "Failed";
        }

        public async Task<string> DeleteAsync(int userId)
        {
            var kitchen = await _kitchenRepository.GetKitchenByUserId(userId);
            if (kitchen == null) return "Failed";
            var trans = _kitchenRepository.BeginTransaction();
            try
            {
                await _kitchenRepository.DeleteByIdAsync(kitchen!.Id);
                await trans.CommitAsync();
                return "Success";
            }
            catch (Exception)
            {
                await trans.RollbackAsync();
                return "Failed";
            }
        }

        public async Task<string> EditAsync(UserDTOs oldUser,UserDTOs newUser)
        {
            var kitchen = await _kitchenRepository.GetKitchenByUserId((int) oldUser.id!);
            if (kitchen == null) return "Failed";

            kitchen.ManageId = (int)newUser.ManageId!;
            kitchen.Description = newUser.Description ?? kitchen.Description;

            var result =  _kitchenRepository.UpdateAsync(kitchen);
            if (result == null) return "Failed";
            return "Success";

        }

        public async Task<UserDTOs> GetByIdAsync(int id)
        {
            UserDTOs user = new UserDTOs();
            var kitchen = await _kitchenRepository.GetKitchenByUserId(id);
            user.id = kitchen!.Id;
            user.Description = kitchen.Description;
            user.ManageId = kitchen.ManageId;
            return user;
        }

        public Task<List<UserDTOs>> GetListAsync(string type)
        {
            throw new NotImplementedException();
        }
    }
}