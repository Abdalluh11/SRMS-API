//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using SRMS.Data.Entities.Identity;
//using SRMS.Infrustructure.Abstracts;
//using SRMS.Infrustructure.Context;
//using SRMS.Infrustructure.Repositories;
//using SRMS.Service.Abstracts;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace SRMS.Service.Implementations.UserChildrenService
//{
//    public class KitchenDepartmentService(
//                         IKitchenDepartmentRepository  kitchenDepartmentRepository,
//                         IAccountRepository accountRepository,
//                         ISubInventoryRepository subInventoryRepository,
//                         IInventoryRepository inventoryRepository,
//                         UserManager<User> userManager,
//                         IHttpContextAccessor httpContextAccessor,
//                         SRMSDbContext applicationDBContext,
//                         IUrlHelper urlHelper) : ApplicationUserService(userManager,
//                                                      httpContextAccessor,
//                                                      applicationDBContext,
//                                                      urlHelper)
//    {
//        private IKitchenDepartmentRepository _kitchenDepartmentRepository = kitchenDepartmentRepository;
//        private IAccountRepository _accountRepository = accountRepository;
     
//        private ISubInventoryRepository _subInventoryRepository = subInventoryRepository;
//        private IInventoryRepository _inventoryRepository = inventoryRepository;
//        public override IUserConnector CreateChildren()
//        {
//            return new KitchenDepartmentConnector(_kitchenDepartmentRepository,
//                                                  _inventoryRepository,
//                                                  _accountRepository, 
//                                                  _subInventoryRepository);
//        }
//    }
//}