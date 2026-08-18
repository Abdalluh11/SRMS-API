using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.ApplicationUser.Queries.Results;
using SRMS.Core.Features.EmployeeCore.Queries.Models;
using SRMS.Core.Features.EmployeeCore.Queries.Responses;
using SRMS.Core.Resources;
using SRMS.Data.DTOs;
using SRMS.Data.Entities.Identity;
using SRMS.Data.Entities.ViewModels;
using SRMS.Infrustructure.Abstracts;
using SRMS.Service.Abstracts;


namespace SRMS.Core.Features.EmployeeCore.Queries.Handlers
{
    public class EmployeeQueryHandler : ResponseHandler,
     IRequestHandler<GetAllEmployeeQuery, Response<GetAllEmployeeResponse>>
    {

        #region Fields
        private readonly ISystemServiceManager _systemServiceManager;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResources> _sharedResources;
        #endregion

        #region Constructors
        public EmployeeQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
                                   ISystemServiceManager systemServiceManager,
                                   IMapper mapper
            ) : base(stringLocalizer)
        {
            _mapper = mapper;
            _sharedResources = stringLocalizer;
            _systemServiceManager = systemServiceManager;
        }
        #endregion

        public async Task<Response<GetAllEmployeeResponse>> Handle(GetAllEmployeeQuery request, CancellationToken cancellationToken)
        {
            List<UserRespone> result = await _systemServiceManager.userPartyDetailsService.GetEmployeesAsync();

            List<GetAllEmployeeResponse> list = _mapper.Map<List<GetAllEmployeeResponse>>(result);

            return Success<GetAllEmployeeResponse>(list);
        }

    }


}


