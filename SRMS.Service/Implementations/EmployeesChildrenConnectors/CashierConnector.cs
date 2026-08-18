using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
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
    /*
    {
  "userName": "Cashier1",
  "email": "Cashier1@gmail.com",
  "password": "Cashier1@",
  "confirmPassword": "Cashier1@",
  "userType": "Party",
  "roleName": "Cashier Takeaway",
  "partyTypePos": "Employee",
  "firstName":"PartyType",
  "middleName": "Employee",
  "lastName":"Cashier1",
  "phone": "Cashier1",
  "city": "Cashier1",
  "street": "Cashier1",
  "apartmentNumber": "Cashier1",
  "salary": 500,
  "jobName": "Cashier",
  "departmentId": 1002,
 "deliveryTakeaway_Flag": true
  
}
     */

    public class CashierConnector(ICashierRepository cashierRepository) : IUserConnector
    {
        private readonly ICashierRepository _cashierRepository = cashierRepository;

        public async Task<string> AddAsync(UserDTOs user, int userId)
        {
            Cashier cashier = new Cashier();
            cashier.Id = userId;

          
            cashier.TakeAwayFlag = user.DeliveryTakeaway_Flag ?? false;
            cashier.LocalFlag = user.Waiter_Flag ?? false;

            var resultCashier = await _cashierRepository.AddAsync(cashier);
            if (resultCashier != null)
            {
                return "Success"; 
            }

            return "Failed";
        }

        public async Task<UserDTOs> GetByIdAsync(int id)
        {

            UserDTOs user = new UserDTOs();
            var cashier = await _cashierRepository.GetCashierByUserId(id);
            user.id = cashier!.Id;
            user.Waiter_Flag = cashier.LocalFlag;
            user.DeliveryTakeaway_Flag = cashier.TakeAwayFlag;
            return user;
        }
        public async Task<string> DeleteAsync(int userId)
        {
            var cashier = await _cashierRepository.GetCashierByUserId(userId);
            if (cashier != null)
            {
                var resultCashier = await _cashierRepository.GetByIdAsync(cashier.Id);
                if (resultCashier != null) return "Success";
                return "Failed";
            }
            return "Failed";
        }

        public async Task<string> EditAsync(UserDTOs oldUser, UserDTOs newUser)
        {
            var existCashier = await _cashierRepository.GetCashierByUserId((int)newUser.id!);
            if (existCashier == null) return "Failed";

            existCashier.TakeAwayFlag = newUser.DeliveryTakeaway_Flag ?? false;
            existCashier.LocalFlag = newUser.Waiter_Flag ?? false;

            var resultCashier = _cashierRepository.UpdateAsync(existCashier);
            if (resultCashier == null) return "Failed";
            return "Success";
        }

        public Task<List<UserDTOs>> GetListAsync(string type)
        {
            throw new NotImplementedException();
        }
    }
}