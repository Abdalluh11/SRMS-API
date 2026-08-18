using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.RoleApp.Quaries.Models;
using SRMS.Core.Resources;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Data.Enums;
using SRMS.Data.Results;
using SRMS.Service.Abstracts;

namespace SRMS.Core.Features.RoleApp.Quaries.Handlers
{
    public class PermissionsRoleQueryHandler : ResponseHandler,
        IRequestHandler<ManageRolePermissionsQuery, Response<ManagePermissionsResult>>
    {
        #region Fileds
        private readonly IRoleService _roleService;
        private readonly RoleManager<Role> _roleManager;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
        #endregion
        #region Constructors
        public PermissionsRoleQueryHandler(IStringLocalizer<SharedResources> stringLocalizer,
                                  IRoleService roleService,
                                  RoleManager<Role> roleManager) : base(stringLocalizer)
        {
            _roleService = roleService;
            _roleManager = roleManager;
            _stringLocalizer = stringLocalizer;
        }
        #endregion

        #region Handle Functions


        //public async Task<Response<ManageClaimsResult>> Handle(ManageRoleClaimsQuery request, CancellationToken cancellationToken)
        //{
        //    var role = await _roleManager.FindByIdAsync(request.Id.ToString());
        //    if (role == null) return NotFound<ManageClaimsResult>(_stringLocalizer[SharedResourcesKeys.RoleNotExist]);
        //    var result = await _roleService.ManageRoleClaimData(role);
        //    List<ManageClaimsResult> list = new List<ManageClaimsResult>();
        //    list.AddRange(result);
        //    return Success<ManageClaimsResult>(list);
        //}

        public async Task<Response<ManagePermissionsResult>> Handle(ManageRolePermissionsQuery request, CancellationToken cancellationToken)
        {
            // check if role is not exist
            var role = await _roleManager.FindByIdAsync(request.Id.ToString());
            if (role == null) return NotFound<ManagePermissionsResult>(_stringLocalizer[SharedResourcesKeys.RoleNotExist]);

            var result = await _roleService.ManageRolePermissionData(role);
            List<ManagePermissionsResult> list = new List<ManagePermissionsResult>();
            list.AddRange(result);
            return Success<ManagePermissionsResult>(list);
         
        }
        
        #endregion
    }
}
