using Microsoft.AspNetCore.Identity;
using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Data.Interfaces;
using SRMS.Infrustructure.Abstracts;  
using SRMS.Infrustructure.Repositories;
using SRMS.Service.Abstracts;
using SRMS.Service.Implementations.PartyConnectors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Implementations
{
    /*
    {
  "userName": "Supplier1",
  "email": "Supplier1@gmail.com",
  "password": "Supplier1@",
  "confirmPassword": "Supplier1@",
  "userType": "Party",
  "roleName": "Supplier",
  "partyTypePos": "Supplier",
  "firstName":"PartyType",
  "middleName": "Supplier",
  "lastName":"Supplier1",
  "phone": "Supplier1",
  "city": "Supplier1",
  "street": "Supplier1",
  "apartmentNumber": "Supplier1"
  
  
}
     */

    public class SupplierConnector(IAccountRepository accountRepository,
                                   ISupplierRepository supplierRepository) : IUserConnector
    {
        private readonly IAccountRepository _accountRepository = accountRepository;
        private readonly ISupplierRepository _supplierRepository = supplierRepository;

        public async Task<string> AddAsync(UserDTOs user, int userId)
        {
            Supplier supplier = new Supplier();
            supplier.Id = userId;

            if (user.AccountId == null)
            {
                // Create Account for Supplier
                Account account = new Account
                {
                    ParentAccountId = null,
                    Balance = 0,
                    Name = "Supplier" + userId,
                    Type = "Sub"
                };

                var result = await _accountRepository.AddAsync(account);

                if (result == null)
                {
                    return "Failed";
                }
                supplier.AccountId = result.Id;
            }
            else
            {
                supplier.AccountId = (int)user.AccountId;
            }

            var resultSupplier = await _supplierRepository.AddAsync(supplier);  

            if (resultSupplier != null)
            {
                return "Success"; 
            }

            return "Failed";  
        }

     

        public async Task<string> DeleteAsync(int userId)
        {
            var supplier = await _supplierRepository.GetSupplierByUserId(userId);

            if (supplier == null) return "Failed";
            var trans = _supplierRepository.BeginTransaction();
            try
            {
                var accountId = supplier.AccountId;
                if (!await _supplierRepository.DeleteByIdAsync(supplier!.Id)) return "Failed";
                if (!await _accountRepository.DeleteByIdAsync(accountId)) return "Failed";
                await trans.CommitAsync();
                return "Success";
            }
            catch (Exception)
            {
                await trans.RollbackAsync();
                return "Failed";
            }
        }

       

        public Task<List<UserDTOs>> GetListAsync(string type)
        {
            throw new NotImplementedException();
        }

        public async Task<string> EditAsync(UserDTOs oldUser, UserDTOs user)
        {
            var oldSupplier = await _supplierRepository.GetSupplierByUserId((int)user.id!);
            if (oldSupplier == null) return "Failed";

          
                return "Success";
        }

        public async Task<UserDTOs> GetByIdAsync(int id)
        {
            UserDTOs user = new UserDTOs();
            var supplier = await _supplierRepository.GetSupplierByUserId(id);
            user.id = supplier!.Id;
            user.AccountId = supplier!.AccountId;
            return user;
        }
    }
}
