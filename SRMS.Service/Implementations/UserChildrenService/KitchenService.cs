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

//namespace SRMS.Service.Implementations
//{
//    public class KitchenService(
//                         IInventoryRepository inventoryRepository,
//                         IAccountRepository accountRepository,
//                         IKitchenRepository kitchenRepository,
//                         ISubInventoryRepository subInventoryRepository,


//                         UserManager<User> userManager,
//                         IHttpContextAccessor httpContextAccessor,
//                         SRMSDbContext applicationDBContext,
//                         IUrlHelper urlHelper) : ApplicationUserService(userManager,
//                                                      httpContextAccessor,
//                                                      applicationDBContext,
//                                                      urlHelper)
//    {
//        private IInventoryRepository _inventoryRepository = inventoryRepository;
//        private IAccountRepository _accountRepository = accountRepository;
//        private IKitchenRepository _kitchenRepository = kitchenRepository;

//        private ISubInventoryRepository _subInventoryRepository = subInventoryRepository;

//        public override IUserConnector CreateChildren()
//        {
//            return new KitchenConnector(_inventoryRepository, _accountRepository, _kitchenRepository, _subInventoryRepository);
//        }
//    }
//}
