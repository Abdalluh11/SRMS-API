using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.RoleApp.Quaries.Models;
using SRMS.Core.Features.RoleApp.Quaries.Results;

using SRMS.Core.Resources;
using SRMS.Core.Wrappers;
using SRMS.Data.Entities.Identity;
using SRMS.Service.Abstracts;
using SRMS.Service.Implementations;

namespace SRMS.Core.Features.RoleApp.Quaries.Handlers
{
    public class RoleQueryHandler : ResponseHandler,
       IRequestHandler<GetRolesListQuery, Response<GetRolesListResult>>,
       IRequestHandler<GetRoleByIdQuery, Response<GetRoleByIdResult>>,
       IRequestHandler<GetRolePaginationQuery, PaginatedResult<GetRolePaginationResponse>>
    {
        #region Fields
        private readonly IRoleService _roleService;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
        private readonly RoleManager<Role> _roleManager;
        #endregion
        #region Constructors
        public RoleQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
                               IRoleService roleService,
                                IMapper mapper,
                               RoleManager<Role> roleManager) : base(stringLocalizer)
        {
            _roleService = roleService;
            _mapper = mapper;
            _stringLocalizer = stringLocalizer;
            _roleManager = roleManager;
        }
        #endregion
        #region Handle Functions
        public async Task<Response<GetRolesListResult>> Handle(GetRolesListQuery request, CancellationToken cancellationToken)
        {
            var roles = await _roleService.GetRolesList();
            var result = _mapper.Map<List<GetRolesListResult>>(roles);
            List<GetRolesListResult> list = new List<GetRolesListResult>();
            list.AddRange(result);
            return Success<GetRolesListResult>(list);
        }

        public async Task<Response<GetRoleByIdResult>> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
        {
            var role = await _roleService.GetRoleById(request.Id);
            if (role == null) return NotFound<GetRoleByIdResult>(_stringLocalizer[SharedResourcesKeys.RoleNotExist]);
            var result = _mapper.Map<GetRoleByIdResult>(role);
            List<GetRoleByIdResult> list = new List<GetRoleByIdResult>();
            list.AddRange(result);
            return Success<GetRoleByIdResult>(list);
        }

        public async Task<PaginatedResult<GetRolePaginationResponse>> Handle(GetRolePaginationQuery request, CancellationToken cancellationToken)
        {
            var query = _roleService.GetRoleQueryable();

            var result = await _mapper
                .ProjectTo<GetRolePaginationResponse>(query)
                .ToPaginatedListAsync(request.PageNumber, request.PageSize);

            return result;
        }



        #endregion
    }
}
