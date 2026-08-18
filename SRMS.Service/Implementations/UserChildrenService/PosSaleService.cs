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
//    public class PosSaleService : ApplicationUserService
//    {


//        private readonly IAccountRepository _accountRepository;
//        private readonly IPosSaleRepository _posSaleRepository;
//        public PosSaleService(
//                              IPosSaleRepository posSaleRepository,
//                              IAccountRepository accountRepository,

//                             UserManager<User> userManager,
//                             IHttpContextAccessor httpContextAccessor,
//                             SRMSDbContext applicationDBContext,
//                             IUrlHelper urlHelper) : base(userManager,
//                                                          httpContextAccessor,
//                                                          applicationDBContext,
//                                                          urlHelper)
//        {
//            _posSaleRepository = posSaleRepository;
//            _accountRepository = accountRepository;
//        }

//        public override IUserConnector CreateChildren()
//        {
//            return new PosSaleConnector(_posSaleRepository, _accountRepository);
//        }
//    }
//}
