using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.RoleApp.Commands.Models;
using SRMS.Core.Features.RoleApp.Quaries.Results;
using SRMS.Core.Resources;
using SRMS.Service.Abstracts;
namespace SRMS.Core.Features.RoleApp.Commands.Handlers
{
    public class RoleCommandHandler : ResponseHandler,
        IRequestHandler<AddRoleCommand, Response<GetRoleByIdResult>>,
        IRequestHandler<EditRoleCommand, Response<string>>,
        IRequestHandler<DeleteRoleCommand, Response<string>>
    {
        #region MyRegion
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
        private readonly IRoleService _roleService;
        private readonly IMapper _mapper;

        #endregion
        #region MyRegion
        public RoleCommandHandler(IStringLocalizer<SharedResources> stringLocalizer,
                                  IMapper mapper,
                                  IRoleService roleService) : base(stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _roleService = roleService;
            _mapper = mapper;
        }

        #endregion
        #region MyRegion
        public async Task<Response<GetRoleByIdResult>> Handle(AddRoleCommand request, CancellationToken cancellationToken)
        {
            var result = await _roleService.AddRoleAsync(request.RoleName);
            var role = await _roleService.GetRoleByName(request.RoleName);
            var roleRetun = _mapper.Map<GetRoleByIdResult>(role);
            List<GetRoleByIdResult> list = new List<GetRoleByIdResult>();
            list.Add(roleRetun);
            if (result == "Success") return Success<GetRoleByIdResult>(list);
            return BadRequest<GetRoleByIdResult>(_stringLocalizer[SharedResourcesKeys.AddFailed]);
        }

        public async Task<Response<string>> Handle(EditRoleCommand request, CancellationToken cancellationToken)
        {
            var result = await _roleService.EditRoleAsync(request);
            if (result == "notFound") return NotFound<string>("");
            else if (result == "Success") return Updated<string>(_stringLocalizer[SharedResourcesKeys.Updated]);
            else
                return BadRequest<string>(result);
        }

        public async Task<Response<string>> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
        {
            var result = await _roleService.DeleteRoleAsync(request.Id);
            if (result == "NotFound") return NotFound<string>("");
            else if (result == "Used") return BadRequest<string>(_stringLocalizer[SharedResourcesKeys.RoleIsUsed]);
            else if (result == "Success") return Deleted<string>(_stringLocalizer[SharedResourcesKeys.Deleted]);
            else
                return BadRequest<string>(result);
        }

        #endregion

    }
}
