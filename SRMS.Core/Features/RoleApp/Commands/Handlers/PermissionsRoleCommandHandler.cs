using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.RoleApp.Commands.Models;
using SRMS.Core.Resources;
using SRMS.Service.Abstracts;

namespace SRMS.Core.Features.RoleApp.Commands.Handlers
{
    public class PermissionsRoleCommandHandler : ResponseHandler,
         IRequestHandler<UpdateRolePermissionsCommand, Response<string>>
    {
        #region Fileds
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
        private readonly IRoleService _roleService;

        #endregion
        #region Constructors
        public PermissionsRoleCommandHandler(IStringLocalizer<SharedResources> stringLocalizer,
                                    IRoleService roleService) : base(stringLocalizer)
        {
            _roleService = roleService;
            _stringLocalizer = stringLocalizer;
        }
        #endregion
        #region Handle Functions
        public async Task<Response<string>> Handle(UpdateRolePermissionsCommand request, CancellationToken cancellationToken)
        {
            var result = await _roleService.UpdateRolePermissions(request);
            switch (result)
            {
                case "roleIsNull": return NotFound<string>(_stringLocalizer[SharedResourcesKeys.RoleNotExist]);
                case "FailedToRemoveOldClaims": return BadRequest<string>(_stringLocalizer[SharedResourcesKeys.FailedToRemoveOldClaims]);
                case "FailedToAddNewClaims": return BadRequest<string>(_stringLocalizer[SharedResourcesKeys.FailedToAddNewClaims]);
                case "FailedToUpdateClaims": return BadRequest<string>(_stringLocalizer[SharedResourcesKeys.FailedToUpdateClaims]);
            }

            return Updated<string>(_stringLocalizer[SharedResourcesKeys.SuccessToUpdateClaims]);
        }


        #endregion
    }
}
