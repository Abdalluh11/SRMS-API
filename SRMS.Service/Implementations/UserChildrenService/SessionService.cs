//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using SRMS.Data.Entities.Identity;
//using SRMS.Infrustructure.Abstracts;
//using SRMS.Infrustructure.Context;
//using SRMS.Infrustructure.Repositories;
//using SRMS.Service.Abstracts;
//using SRMS.Service.Implementations;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace SRMS.Service.Implementations.UserPoster
//{
//    public class SessionService : ApplicationUserService
//    {


//        private readonly ISessionRepository _sessionRepository;
//        private readonly IFeedbackSourceRepository _feedbackSourceRepository;
//        public SessionService(
//                              IFeedbackSourceRepository feedbackSourceRepository,
//                              ISessionRepository sessionRepository,
         
//                             UserManager<User> userManager,
//                             IHttpContextAccessor httpContextAccessor, 
//                             SRMSDbContext applicationDBContext, 
//                             IUrlHelper urlHelper) : base(userManager,
//                                                          httpContextAccessor,
//                                                          applicationDBContext,
//                                                          urlHelper)
//        {
//            _feedbackSourceRepository = feedbackSourceRepository;
//            _sessionRepository = sessionRepository;
//        }        
       
//        public override IUserConnector CreateChildren()
//        {
//            return new SessionConnector(_feedbackSourceRepository, _sessionRepository);
//        }
//    }
//}


////case "Session":
//////return new SessionService(_feedbackSourceRepository, _sessionRepository);
////case "PosSale":
////    return new PosSaleService(_posSaleRepository, _accountRepository);
////case "MainInventory":
////    return new MainInventoryService(_inventoryRepository, _accountRepository, _mainInventoryRepository);
////case "Kitchen":
////    return new KitchenService(_inventoryRepository, _accountRepository, _kitchenRepository, _subInventoryRepository);
////default:
////    throw new ArgumentException("Invalid UserType");