using Microsoft.Identity.Client;
using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Data.Interfaces;
using SRMS.Infrustructure.Abstracts;  // تم تصحيح الإملاء
using SRMS.Infrustructure.Repositories;
using SRMS.Service.Abstracts;
using SRMS.Service.Implementations.EmployeesChildrenConnectors;
using SRMS.Service.Implementations.PartyConnectors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Implementations
{
    public class EmployeeConnector(IAdminRepository adminRepository,
                                   IOtherEmployeeRepository otherEmployeeRepository,
                                   IProductionManagerRepository productionManagerRepository,
                                   IDeliveryPersonRepository deliveryPersonRepository,
                                   ICashierRepository cashierRepository,
                                   IEmployeeRepository employeeRepository,
                                   IAccountRepository accountRepository,
                                   IInventoryManagerRepository inventoryManagerRepository) : IUserConnector
    {
        private readonly IAccountRepository _accountRepository = accountRepository;
        private readonly IEmployeeRepository _employeeRepository = employeeRepository;
        private readonly IAdminRepository _adminRepository = adminRepository;
        private readonly ICashierRepository _cashierRepository = cashierRepository;
        private readonly IDeliveryPersonRepository _deliveryPersonRepository = deliveryPersonRepository;
        private readonly IOtherEmployeeRepository _otherEmployeeRepository = otherEmployeeRepository;
        private readonly IProductionManagerRepository _productionManagerRepository = productionManagerRepository;
        private readonly IInventoryManagerRepository _inventoryMangerRepository = inventoryManagerRepository;

        public async Task<string> AddAsync(UserDTOs user, int userId)
        {
            Employee employee = new Employee();
            employee.Id = userId;

            if (user.ImageUrl != null)
            {
                employee.ImageUrl = user.ImageUrl;
            }
            
            employee.Salary = user.Salary;
            employee.JobName = user.JobName ?? " ";
            employee.HireDate = DateTime.UtcNow;

            // Create Account for Employee
            Account account = new Account
            {
                ParentAccountId = null,
                Balance = 0,
                Name = "Employee" + userId,
                Type = "Sub"
            };

            var result = await _accountRepository.AddAsync(account);
            if (result == null) return "Failed";

            employee.AccountId = result.Id;
            if (user.DepartmentId != null)
            {
                employee.DepartmentId = (int)user.DepartmentId;
            }

            // Add employee
            var resultEmployee = await _employeeRepository.AddAsync(employee);
            if (resultEmployee == null) return "Failed";

            // Create children and check result
            IUserConnector entity = CreateEmployeeChildren(user.JobName!);
            var childResult = await entity.AddAsync(user, userId);  // تم إضافة await وفحص
            return childResult == "Success" ? "Success" : "Failed";
        }

        public IUserConnector CreateEmployeeChildren(string jobName)
        {
            if (jobName == null) throw new ArgumentException("Invalid Job Name");

            switch (jobName)
            {
                case "Admin":
                    return new AdminConnector(_adminRepository);
                case "Cashier":
                    return new CashierConnector(_cashierRepository);
                case "DeliveryPerson":
                    return new DeliveryPersonConnector(_deliveryPersonRepository);
                case "InventoryManager":
                    return new InventoryManagerConnector(_inventoryMangerRepository);
                case "ProductionManager":
                    return new ProductionManagerConnector(_productionManagerRepository);
                default:
                    //case "OtherEmployee":
                    return new OtherEmployeeConnector(_otherEmployeeRepository);
              
                    //throw new ArgumentException("Invalid JobName");
            }
        }

        public async Task<string> DeleteAsync(int userId)
        {
            var employee = await _employeeRepository.GetEmployeeByUserId(userId);

            if (employee == null) return "Failed";
            var trans = _employeeRepository.BeginTransaction();
            try
            {
                // Create children and check result
                IUserConnector entity = CreateEmployeeChildren(employee.JobName);
                var childResult = await entity.DeleteAsync(employee.Id);
                if (childResult != "Success") return "Failed";

                var employeeResult = await _employeeRepository.DeleteByIdAsync(employee!.Id);
                if (!employeeResult) return "Failed";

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
            var existEmployee = await _employeeRepository.GetEmployeeByUserId((int) newUser.id!);

            //// if employee is null and user is not employee = "Failed"
            if (existEmployee == null) return "Failed";
            if (newUser.ImageUrl != null)
            {
                existEmployee.ImageUrl = newUser.ImageUrl;
            }

            existEmployee.Salary = newUser.Salary;
            if (newUser.DepartmentId != null)
            {
                existEmployee.DepartmentId = (int) newUser.DepartmentId!;
            }
            IUserConnector entity = CreateEmployeeChildren(newUser.JobName!);
           
            if (newUser.JobName != existEmployee.JobName )
            {
                // add new jobName 
                var newResult = await entity.AddAsync(newUser, (int) newUser!.id!);  
                if(newResult == "Failed") return "Failed";

                // remove old job name
                IUserConnector entityRemove = CreateEmployeeChildren(existEmployee.JobName!);
                var removeResult = await entityRemove.DeleteAsync((int)newUser!.id!);
                if (removeResult == "Failed") return "Failed";
            }
            else
            {
                // if oldJobName = newJobName
                var createResult = await entity.EditAsync(oldUser, newUser);
                if (createResult == "Failed") return "Failed";
            }

            existEmployee.JobName = newUser.JobName ?? " ";
            var resultEmployee = _employeeRepository.UpdateAsync(existEmployee);
            if (resultEmployee == null) return "Failed";
            return "Success";

        }

        public async Task<UserDTOs> GetByIdAsync(int id)
        {
            var employee = await _employeeRepository.GetEmployeeByUserId(id);
            IUserConnector entity = CreateEmployeeChildren(employee!.JobName!);
            var user = await entity.GetByIdAsync(id);

            user.DepartmentId = employee.DepartmentId;
            user.AccountId = employee.AccountId;
            user.JobName = employee.JobName;
            user.Salary = employee.Salary;
            user.ImageUrl = employee.ImageUrl;
          
            return user;
        }

        public Task<List<UserDTOs>> GetListAsync(string type)
        {
            throw new NotImplementedException();
        }
    }
}