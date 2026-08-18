//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Routing;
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
//    internal class MainInventoryService ( IAccountRepository accountRepository,
//                                            IMainInventoryRepository mainInventoryRepository,
//                                            IInventoryRepository inventoryRepository,

//                                            UserManager<User> userManager,
//                                            IHttpContextAccessor httpContextAccessor,
//                         SRMSDbContext applicationDBContext,
//                         IUrlHelper urlHelper) : ApplicationUserService(userManager,
//                                                      httpContextAccessor,
//                                                      applicationDBContext,
//                                                      urlHelper)
//    {
//    private IAccountRepository _accountRepository = accountRepository;
//    private IMainInventoryRepository _mainInventoryRepository = mainInventoryRepository;
//    private IInventoryRepository _inventoryRepository = inventoryRepository;
//    public override IUserConnector CreateChildren()
//    {
//        return new MainInventoryConnector( _inventoryRepository,
//                                              _accountRepository,
//                                              _mainInventoryRepository);
//    }
//}
//}