using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SRMS.Data.DTOs;
using SRMS.Data.Entities.Identity;
using SRMS.Data.Interfaces;
using SRMS.Infrustructure.Abstracts;  
using SRMS.Infrustructure.Context;
using SRMS.Infrustructure.Repositories;
using SRMS.Service.Abstracts;
using SRMS.Service.Implementations.UserChildrenConnectors;
using System.Runtime.InteropServices.Marshalling;

namespace SRMS.Service.Implementations
{
    public class ApplicationUserService(
        ISystemRepositoryManager systemRepositoryManager,
                                      //IFeedbackSourceRepository feedbackSourceRepository,
                                      //ISessionRepository sessionRepository,
                                      //IPosSaleRepository posSaleRepository,
                                      //IAccountRepository accountRepository,
                                      //IInventoryRepository inventoryRepository,
                                      //IMainInventoryRepository mainInventoryRepository,
                                      //IKitchenRepository kitchenRepository,
                                      //ISubInventoryRepository subInventoryRepository,
                                      //IKitchenDepartmentRepository kitchenDepartmentRepository,

                                      //ICustomerRepository customerRepository,
                                      //IEmployeeRepository employeeRepository,
                                      //IAdminRepository adminRepository,
                                      //IOtherEmployeeRepository otherEmployeeRepository,
                                      //IProductionManagerRepository productionManagerRepository,
                                      //IDeliveryPersonRepository deliveryPersonRepository,
                                      //ICashierRepository cashierRepository,
                                      //ISupplierRepository supplierRepository,
                                      //IPartyRepository partyRepository,
                                      //IPartiesPhoneRepository partiesPhoneRepository,
                                      //IPartiesAddressRepository partiesAddressRepository,
                                      //IInventoryManagerRepository inventoryManagerRepository,
                                      UserManager<User> userManager,
                                      IHttpContextAccessor httpContextAccessor,
                                      SRMSDbContext applicationDBContext,
                                      RoleManager<Role> roleManager,
                                      IUrlHelper urlHelper) : IApplicationUserService 
    {
        #region Fields
        private readonly ISystemRepositoryManager _systemRepositoryManager = systemRepositoryManager;
        //private readonly IFeedbackSourceRepository _feedbackSourceRepository = feedbackSourceRepository;
        //private readonly ISessionRepository _sessionRepository = sessionRepository;

        //private readonly IPosSaleRepository _posSaleRepository = posSaleRepository;
        //private readonly IAccountRepository _accountRepository = accountRepository;

        //private readonly IInventoryRepository _inventoryRepository = inventoryRepository;
        //private readonly IMainInventoryRepository _mainInventoryRepository = mainInventoryRepository;
        //private readonly ISubInventoryRepository _subInventoryRepository = subInventoryRepository;
        //private readonly IKitchenRepository _kitchenRepository = kitchenRepository;
        //private readonly IKitchenDepartmentRepository _kitchenDepartmentRepository = kitchenDepartmentRepository;

        //private readonly ICustomerRepository _customerRepository = customerRepository;
        //private readonly IPartiesPhoneRepository _partiesPhoneRepository = partiesPhoneRepository;
        //private readonly IPartiesAddressRepository _partiesAddressRepository = partiesAddressRepository;
        //private readonly IEmployeeRepository _employeeRepository = employeeRepository;
        //private readonly IAdminRepository _adminRepository = adminRepository;
        //private readonly ICashierRepository _cashierRepository = cashierRepository;
        //private readonly IDeliveryPersonRepository _deliveryPersonRepository = deliveryPersonRepository;
        //private readonly IOtherEmployeeRepository _otherEmployeeRepository = otherEmployeeRepository;
        //private readonly IProductionManagerRepository _productionManagerRepository = productionManagerRepository;
        //private readonly ISupplierRepository _supplierRepository = supplierRepository;
        //private readonly IPartyRepository _partyRepository = partyRepository;
        //private readonly IInventoryManagerRepository _inventoryManagerRepository = inventoryManagerRepository;
        private readonly UserManager<User> _userManager = userManager;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly SRMSDbContext _applicationDBContext = applicationDBContext;
        private readonly IUrlHelper _urlHelper = urlHelper;
        private readonly RoleManager<Role> _roleManager = roleManager;
       

        #endregion
        #region Handle Functions
        public async Task<string> AddAsync(UserDTOs user)
        {
            var role = await _roleManager.FindByIdAsync(user.roleId.ToString());
            if (role == null) return "RoleIsNotExist";

            await using var trans = await _applicationDBContext.Database.BeginTransactionAsync();
            try
            {
                var usercreate = new User
                {
                    Email = user.Email.Trim(),
                    UserName = user.UserName.Trim(),
                    PhoneNumber = string.IsNullOrWhiteSpace(user.Phone) ? null : user.Phone.Trim(),
                    SystemUser = user.UserType,
                    RoleId = user.roleId,
                    IsActive = user.IsActive
                };

                if (await _userManager.FindByEmailAsync(usercreate.Email) is not null)
                    return "EmailIsExist";

                if (await _userManager.FindByNameAsync(usercreate.UserName) is not null)
                    return "UserNameIsExist";

                var createResult = await _userManager.CreateAsync(usercreate, user.Password);
                if (!createResult.Succeeded)
                    return string.Join(",", createResult.Errors.Select(error => error.Description));

                var roleResult = await _userManager.AddToRoleAsync(usercreate, role.Name!);
                if (!roleResult.Succeeded)
                    return string.Join(",", roleResult.Errors.Select(error => error.Description));

                var entity = CreateChildren(user.UserType);
                var childResult = await entity.AddAsync(user, usercreate.Id);
                if (childResult != "Success")
                    return "Failed";

                await trans.CommitAsync();
                return "Success";
            }
            catch (Exception)
            {
                await trans.RollbackAsync();
                return "Failed";
            }
        }
        public async Task<string> EditAsync(UserDTOs user)
        {
            await using var trans = await _applicationDBContext.Database.BeginTransactionAsync();
            try
            {
                var existUser = await _userManager.FindByIdAsync(user.id.ToString()!);
                if (existUser == null) return "UserIsNotExist";
                var existUserEmail = await _userManager.FindByEmailAsync(user.Email!);
                if (existUserEmail != null && existUserEmail.Id != user.id) return "EmailIsExist";
                var userByUserName = await _userManager.FindByNameAsync(user.UserName!);
                if (userByUserName != null && userByUserName.Id != user.id) return "UserNameIsExist";

                var entity = CreateChildren(existUser.SystemUser);
                var oldUser = await entity.GetByIdAsync(existUser.Id);
                oldUser.UserName = existUser.UserName!;
                oldUser.Email = existUser.Email!;
                oldUser.UserType = existUser.SystemUser;
                oldUser.PartyTypePos = user.PartyTypePos ?? "Supplier";
                if (await entity.EditAsync(oldUser, user) != "Success") return "Failed";

                existUser.UserName = user.UserName;
                existUser.Email = user.Email;
                existUser.PhoneNumber = user.Phone;
                var updateResult = await _userManager.UpdateAsync(existUser);
                if (!updateResult.Succeeded) return "Failed";
                await trans.CommitAsync();
                return "Success";
            }
            catch (Exception)
            {
                await trans.RollbackAsync();
                return "Failed";
            }
        }

        public async Task<string> DeleteAsync(int userId)
        {
            await using var trans = await _applicationDBContext.Database.BeginTransactionAsync();
            try
            {
                var user = await _userManager.FindByIdAsync(userId.ToString());
                if (user == null) return "UserIsNotExist";
                var entity = CreateChildren(user.SystemUser);
                if (await entity.DeleteAsync(userId) != "Success") return "Failed";
                var result = await _userManager.DeleteAsync(user);
                if (!result.Succeeded) return "Failed";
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
        public IUserConnector CreateChildren(string systemUserType)
        {
            if (systemUserType == null) throw new ArgumentException("Invalid UserType");

            switch (systemUserType)
            {
                case "Session":
                    return new SessionConnector(_systemRepositoryManager.feedbackSourceRepository,
                                                _systemRepositoryManager.sessionRepository);
                //case "PosSale":
                //    return new PosSaleConnector(_posSaleRepository, _accountRepository);

                //case "MainInventory":
                //    return new MainInventoryConnector(_inventoryRepository, _accountRepository, _mainInventoryRepository);
                case "Kitchen":
                    return new KitchenConnector(_systemRepositoryManager.inventoryRepository,
                                                 _systemRepositoryManager.accountRepository,
                                                 _systemRepositoryManager.kitchenRepository,
                                                 _systemRepositoryManager.subInventoryRepository);
                case "KitchenDepartment":
                    return new KitchenDepartmentConnector(_systemRepositoryManager.kitchenDepartmentRepository,
                                                          _systemRepositoryManager.inventoryRepository,
                                                          _systemRepositoryManager.accountRepository,
                                                          _systemRepositoryManager.subInventoryRepository);
                case "Party":
                    return new PartyConnector(_systemRepositoryManager.feedbackSourceRepository,
                                              _systemRepositoryManager.customerRepository,
                                              _systemRepositoryManager.employeeRepository,
                                              _systemRepositoryManager.accountRepository,
                                              _systemRepositoryManager.adminRepository,
                                              _systemRepositoryManager.otherEmployeeRepository,
                                              _systemRepositoryManager.productionManagerRepository,
                                              _systemRepositoryManager.deliveryPersonRepository,
                                              _systemRepositoryManager.cashierRepository,
                                              _systemRepositoryManager.supplierRepository,
                                              _systemRepositoryManager.partyRepository,
                                              _systemRepositoryManager.partiesPhoneRepository,
                                              _systemRepositoryManager.partiesAddressRepository,
                                              _systemRepositoryManager.inventoryManagerRepository);
                default:
                    return new OtherUserConnector();
            }
        }

        #endregion
    }
}


////using DevExpress.CodeParser;
////using DevExpress.Xpo;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using SRMS.Data.DTOs;
//using SRMS.Data.Entities.Identity;
//using SRMS.Infrustructure.Context;
//using SRMS.Service.Abstracts;
//using System.Runtime.InteropServices.Marshalling;

//namespace SRMS.Service.Implementations
//{
//    public class ApplicationUserService : IApplicationUserService
//    {
//        #region Fields
//        private readonly UserManager<User> _userManager;
//        private readonly IHttpContextAccessor _httpContextAccessor;
//        private readonly SRMSDbContext _applicationDBContext;
//        private readonly IUrlHelper _urlHelper;

//        #endregion
//        #region Constructors
//        public ApplicationUserService(UserManager<User> userManager,
//                                      IHttpContextAccessor httpContextAccessor,
//                                      SRMSDbContext applicationDBContext,
//                                      IUrlHelper urlHelper)
//        {
//            _userManager = userManager;
//            _httpContextAccessor = httpContextAccessor;
//            _applicationDBContext = applicationDBContext;
//            _urlHelper = urlHelper;
//        }



//        #endregion
//        #region Handle Functions
//        public async Task<string> AddAsync(UserDTOs user)
//        {
//            var trans = await _applicationDBContext.Database.BeginTransactionAsync();
//            try
//            {

//                User userOne = new User();
//                userOne.UserName = user.UserName;
//                userOne.Email = user.Email;
//                userOne.


//                //if Email is Exist
//                var existUser = await _userManager.FindByEmailAsync(user.Email!);
//                //email is Exist
//                if (existUser != null) return "EmailIsExist";

//                //if username is Exist
//                var userByUserName = await _userManager.FindByNameAsync(user.UserName!);
//                //username is Exist
//                if (userByUserName != null) return "UserNameIsExist";
//                //Create

//                var createResult = await _userManager.CreateAsync(user, password);
//                //Failed
//                if (!createResult.Succeeded)
//                    return string.Join(",", createResult.Errors.Select(x => x.Description).ToList());

//                await _userManager.AddToRoleAsync(user, "User");

//                ////Send Confirm Email
//                //var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
//                //var resquestAccessor = _httpContextAccessor.HttpContext.Request;
//                //var returnUrl = resquestAccessor.Scheme + "://" + resquestAccessor.Host + _urlHelper.Action("ConfirmEmail", "Authentication", new { userId = user.Id, code = code });
//                //var message = $"To Confirm Email Click Link: <a href='{returnUrl}'>Link Of Confirmation</a>";
//                ////$"/Api/V1/Authentication/ConfirmEmail?userId={user.Id}&code={code}";
//                ////message or body
//                //await _emailsService.SendEmail(user.Email, message, "ConFirm Email");

//                await trans.CommitAsync();
//                return "Success";
//            }
//            catch (Exception)
//            {
//                await trans.RollbackAsync();
//                return "Failed";
//            }

//        }
//        #endregion
//    }
//}
