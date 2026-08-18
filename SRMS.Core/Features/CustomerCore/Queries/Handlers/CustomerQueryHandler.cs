//using AutoMapper;
//using MediatR;
//using Microsoft.Extensions.Localization;
//using SRMS.Core.Bases;
//using SRMS.Core.Features.CustomerCore.Queries.Models;
//using SRMS.Core.Features.CustomerCore.Queries.Responses;
//using SRMS.Core.Features.EmployeeCore.Queries.Responses;
//using SRMS.Core.Resources;
//using SRMS.Infrustructure.Abstracts;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace SRMS.Core.Features.CustomerCore.Queries.Handlers
//{
//    public class CustomerQueryHandler : ResponseHandler,
//     IRequestHandler<GetAllCustomerQuery, Response<GetAllCustomerResponse>>
//    {

//        #region Fields
//        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
//        private readonly IUserViewRepository _userViewRepository;
//        private readonly IMapper _mapper;
//        #endregion

//        #region Constructors
//        public CustomerQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
//                                    IMapper mapper,
//                                    IUserViewRepository userViewRepository) : base(stringLocalizer)
//        {
//            _stringLocalizer = stringLocalizer;
//            _userViewRepository = userViewRepository;
//            _mapper = mapper;
//        }
//        #endregion

   

//        public async Task<Response<GetAllCustomerResponse>> Handle(GetAllCustomerQuery request, CancellationToken cancellationToken)
//        {
//            var result = await _userViewRepository.GetAllCustomer();
//            int? userId = result?.UserId;
//            string? username = result?.UserName;
//            string? Email = result?.Email;
//            string? userType = result?.UserName;
//            bool? IsActive = result?.IsActive;

//            GetAllCustomerQuery response = new GetAllCustomerResponse() {

//                UserId = (int)result.UserId;
//                UserName = result.UserName,
//                Email = result.Email,
//                userType = result.userType,
//                IsActive = result.IsActive,
//                RoleName = result.RoleName,
//                FirstName = result.FirstName,
//                MiddleName = result.MiddleName,
//                LastName = result.LastName,
//                PartyType = result.PartyType,
//                Phone = result.Phone,
//                City = result.City,
//                Street = result.Street,
//                ApartmentNumber = result.ApartmentNumber,
//                cusFeedbackSourceId = result.cusFeedbackSourceId
//            }
//            List<GetAllCustomerResponse> customer = _mapper.Map<List<GetAllCustomerResponse>>(request);

//            return Success<GetAllCustomerResponse>(customer);
//        }
//    }


//}