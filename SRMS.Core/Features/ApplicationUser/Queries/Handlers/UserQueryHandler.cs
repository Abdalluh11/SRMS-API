using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.ApplicationUser.Queries.Models;
using SRMS.Core.Features.ApplicationUser.Queries.Results;
using SRMS.Core.Resources;
using SRMS.Core.Wrappers;
using SRMS.Data.DTOs;
using SRMS.Data.Entities.Identity;
using SRMS.Data.Entities.ViewModels;
using SRMS.Service.Abstracts;

namespace SRMS.Core.Features.ApplicationUser.Queries.Handlers
{
    public class UserQueryHandler : ResponseHandler,
         IRequestHandler<GetUserPaginationQuery, PaginatedResult<UserDTOs>>,
         IRequestHandler<GetUserByIdQuery, Response<GetUserByIdResponse>>,
        IRequestHandler<GetAllUserQuery, Response<UserViewResponse> >
    {
        #region Fields
        private readonly ISystemServiceManager _systemServiceManager;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResources> _sharedResources;
        private readonly UserManager<User> _userManager;
        #endregion

        #region Constructors
        public UserQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
                               ISystemServiceManager systemServiceManager,
                                  IMapper mapper,
                                  UserManager<User> userManager) : base(stringLocalizer)
        {
            _mapper = mapper;
            _sharedResources = stringLocalizer;
            _userManager = userManager;
            _systemServiceManager = systemServiceManager;
        }
        #endregion

        #region Handle Functions
        public async Task<PaginatedResult<UserDTOs>> Handle(GetUserPaginationQuery request, CancellationToken cancellationToken)
        {
            var users = _userManager.Users.AsQueryable();
            var paginatedList = await _mapper.ProjectTo<UserDTOs>(users)
                                            .ToPaginatedListAsync(request.PageNumber, request.PageSize);
            return paginatedList;
        }

        public async Task<Response<GetUserByIdResponse>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            //var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id==request.Id);
            var user = await _userManager.FindByIdAsync(request.Id.ToString());
            if (user == null) return NotFound<GetUserByIdResponse>(_sharedResources[SharedResourcesKeys.NotFound]);
            var result = _mapper.Map<GetUserByIdResponse>(user);
            List<GetUserByIdResponse> list = new List<GetUserByIdResponse>();
            return Success<GetUserByIdResponse>(list);
        }

        public async Task<Response<UserViewResponse>> Handle(GetAllUserQuery request, CancellationToken cancellationToken)
        {
            List<UserRespone> result = await _systemServiceManager.userPartyDetailsService.GetAllAsync();

            List<UserViewResponse> list = _mapper.Map<List<UserViewResponse>>(result);

            return Success<UserViewResponse>(list);
        }
        #endregion
    }
}
