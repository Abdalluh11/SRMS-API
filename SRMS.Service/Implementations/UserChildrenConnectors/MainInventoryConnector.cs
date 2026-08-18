using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Abstracts;
using SRMS.Infrustructure.Repositories;
using SRMS.Service.Abstracts;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Implementations
{
    public class MainInventoryConnector(IInventoryRepository inventoryRepository,
                                      IAccountRepository accountRepository,
                                      IMainInventoryRepository mainInventoryRepository) : IUserConnector
    {
        private readonly IInventoryRepository _inventoryRepository = inventoryRepository;
        private readonly IMainInventoryRepository _mainInventoryRepository = mainInventoryRepository;
        private readonly IAccountRepository _accountRepository = accountRepository;

        public async Task<string> AddAsync(UserDTOs user, int userId)
        {
            if (user.UserType == "MainInventory")  
            {
                // Create Account for inventory
                Account account = new Account
                {
                    ParentAccountId = null,
                    Balance = 0,
                    Name = "Main Inventory" + userId,
                    Type = "Sub"
                };

                var result = await _accountRepository.AddAsync(account);  
                if (result == null) return "Failed";

                // Create inventory
                Inventory inventory = new Inventory
                {
                    Name = "Main Inventory" + userId,
                    Location = " ",
                    Type = "Main",
                    AccountId = result.Id  
                };

                var resultInventory = await _inventoryRepository.AddAsync(inventory);
                if (resultInventory == null) return "Failed";

                // Create Main Inventory
                MainInventory mainInventory = new MainInventory
                {
                    Id = userId,
                    InventoryId = resultInventory.Id
                };

                if (user.ManageId == null) return "Failed";
                mainInventory.ManageId = (int)user.ManageId;

                var resultMainInventory = await _mainInventoryRepository.AddAsync(mainInventory);
                if (resultMainInventory != null)
                {
                    return "Success";  
                }
            }

            return "Failed";
        }

        public async Task<string> DeleteAsync(int userId)
        {
            throw new NotImplementedException();
        }

        public Task<string> EditAsync(UserDTOs user)
        {
            throw new NotImplementedException();
        }

        public Task<string> EditAsync(UserDTOs oldUser, UserDTOs newUser)
        {
            throw new NotImplementedException();
        }

        public Task<UserDTOs> GetByIdAsync(int id)
        {
            //UserDTOs user = new UserDTOs();
            //user.id = id;
            //var mainInventory = await _mainInventoryRepository(id);
            //user.Name = kitchenDepartment!.Name;
            //user.KitchenId = kitchenDepartment!.KitchenId;
            //return user;
            throw new NotImplementedException();
        }

        public Task<List<UserDTOs>> GetListAsync(string type)
        {
            throw new NotImplementedException();
        }
    }
}