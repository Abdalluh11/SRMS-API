//using AutoMapper;
//using MediatR;
//using Microsoft.Extensions.Localization;
//using SRMS.Core.Bases;
//using SRMS.Core.Features.EmployeeCore.Queries.Models;
//using SRMS.Core.Features.EmployeeCore.Queries.Responses;
//using SRMS.Core.Features.KitchenCore.Queries.Models;
//using SRMS.Core.Features.KitchenCore.Queries.Responses;
//using SRMS.Core.Resources;
//using SRMS.Infrustructure.Abstracts;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace SRMS.Core.Features.KitchenCore.Queries.Handlers
//{
//    public class KitchenQueryHandler : ResponseHandler,
//        IRequestHandler<GetAllKitchenQuery, Response<GetAllKitchenResponse>>
//    {

//        #region Fields
//        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
//        private readonly IUserViewRepository _userViewRepository;
//        private readonly IMapper _mapper;
//        #endregion

//        #region Constructors
//        public KitchenQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
//                                    IMapper mapper,
//                                    IUserViewRepository userViewRepository) : base(stringLocalizer)
//        {
//            _stringLocalizer = stringLocalizer;
//            _userViewRepository = userViewRepository;
//            _mapper = mapper;
//        }
//        #endregion

       

//        public async Task<Response<GetAllKitchenResponse>> Handle(GetAllKitchenQuery request, CancellationToken cancellationToken)
//        {
//            var result = await _userViewRepository.GetAllEmployee();
//            List<GetAllKitchenResponse> employee = _mapper.Map<List<GetAllKitchenResponse>>(request);
//            return Success<GetAllKitchenResponse>(employee);
//        }
//    }


//}