//using AutoMapper;
//using MediatR;
//using Microsoft.Extensions.Localization;
//using SRMS.Core.Bases;
//using SRMS.Core.Features.EmployeeCore.Queries.Models;
//using SRMS.Core.Features.EmployeeCore.Queries.Responses;
//using SRMS.Core.Features.KitchenDepartmentCore.Queries.Models;
//using SRMS.Core.Features.KitchenDepartmentCore.Queries.Responses;
//using SRMS.Core.Resources;
//using SRMS.Infrustructure.Abstracts;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace SRMS.Core.Features.KitchenDepartmentCore.Queries.Handlers
//{
//    public class KitchenDepartmentQueryHandler : ResponseHandler,
//     IRequestHandler<GetAllKitchenDepartmentQuery, Response<GetAllKitchenDepartmentResponse>>
//    {

//        #region Fields
//        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
//        private readonly IUserViewRepository _userViewRepository;
//        private readonly IMapper _mapper;
//        #endregion

//        #region Constructors
//        public KitchenDepartmentQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
//                                    IMapper mapper,
//                                    IUserViewRepository userViewRepository) : base(stringLocalizer)
//        {
//            _stringLocalizer = stringLocalizer;
//            _userViewRepository = userViewRepository;
//            _mapper = mapper;
//        }
//        #endregion

       
//        public async Task<Response<GetAllKitchenDepartmentResponse>> Handle(GetAllKitchenDepartmentQuery request, CancellationToken cancellationToken)
//        {
//            var result = await _userViewRepository.GetAllKitchenDepartment();
//            List<GetAllKitchenDepartmentResponse> kitchenDepartment = _mapper.Map<List<GetAllKitchenDepartmentResponse>>(request);
//            return Success<GetAllKitchenDepartmentResponse>(kitchenDepartment);
//        }
//    }


//}


