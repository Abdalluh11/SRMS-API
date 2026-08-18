//using AutoMapper;
//using MediatR;
//using Microsoft.Extensions.Localization;
//using SRMS.Core.Bases;
//using SRMS.Core.Features.CustomerCore.Queries.Models;
//using SRMS.Core.Features.KitchenDepartmentCore.Queries.Models;
//using SRMS.Core.Features.KitchenDepartmentCore.Queries.Responses;
//using SRMS.Core.Features.MainInventoryCore.Queries.Models;
//using SRMS.Core.Features.MainInventoryCore.Queries.Responses;
//using SRMS.Core.Resources;
//using SRMS.Infrustructure.Abstracts;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace SRMS.Core.Features.MainInventoryCore.Queries.Handlers
//{
//    public class MainInventoryQueryHandler : ResponseHandler,
//     IRequestHandler<GetAllMainInventoryQuery, Response<GetAllMainInventoryResponse>>
//    {

//        #region Fields
//        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
//        private readonly IUserViewRepository _userViewRepository;
//        private readonly IMapper _mapper;
//        #endregion

//        #region Constructors
//        public MainInventoryQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
//                                    IMapper mapper,
//                                    IUserViewRepository userViewRepository) : base(stringLocalizer)
//        {
//            _stringLocalizer = stringLocalizer;
//            _userViewRepository = userViewRepository;
//            _mapper = mapper;
//        }
//        #endregion


      
          

//        public async Task<Response<GetAllMainInventoryResponse>> Handle(GetAllMainInventoryQuery request, CancellationToken cancellationToken)
//        {
//            var result = await _userViewRepository.GetAllKitchenDepartment();
//            List<GetAllMainInventoryResponse> mainInventory = _mapper.Map<List<GetAllMainInventoryResponse>>(request);
//            return Success<GetAllMainInventoryResponse>(mainInventory);
//        }
//    }


//}


