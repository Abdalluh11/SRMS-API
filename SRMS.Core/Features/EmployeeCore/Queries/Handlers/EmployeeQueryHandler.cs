//using AutoMapper;
//using MediatR;
//using Microsoft.Extensions.Localization;
//using SRMS.Core.Bases;
//using SRMS.Core.Features.Authentication.Queries.Models;
//using SRMS.Core.Features.CustomerCore.Queries.Responses;
//using SRMS.Core.Features.EmployeeCore.Queries.Models;
//using SRMS.Core.Features.EmployeeCore.Queries.Responses;
//using SRMS.Core.Resources;
//using SRMS.Data.DTOs;
//using SRMS.Data.Entities;
//using SRMS.Infrustructure.Abstracts;
//using SRMS.Infrustructure.Repositories;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace SRMS.Core.Features.EmployeeCore.Queries.Handlers
//{
//    public class EmployeeQueryHandler: ResponseHandler,
//     IRequestHandler<GetAllEmployeeQuery, Response<GetAllEmployeeResponse>>
//        {

//        #region Fields
//        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
//        private readonly IUserViewRepository _userViewRepository;
//        private readonly IMapper _mapper;
//        #endregion

//        #region Constructors
//        public EmployeeQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
//                                    IMapper mapper,
//                                    IUserViewRepository userViewRepository     ) : base(stringLocalizer)
//        {
//            _stringLocalizer = stringLocalizer;
//            _userViewRepository = userViewRepository;
//            _mapper = mapper;
//        }
//             #endregion

//        public async Task<Response<GetAllEmployeeResponse>> Handle(GetAllEmployeeQuery request, CancellationToken cancellationToken)
//        {
//            var result = await _userViewRepository.GetAllEmployee();
//            List<GetAllEmployeeResponse> employee = _mapper.Map<List<GetAllEmployeeResponse>>(request);
//            return Success<GetAllEmployeeResponse>(employee);
//        } 
            
//    }
       

//}
        

