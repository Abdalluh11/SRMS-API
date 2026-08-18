using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.Authorization.Filters;
using SRMS.Core.Features.RoleApp.Commands.Models;

//using SRMS.Core.Features.Role.Commands.Models;
using SRMS.Core.Features.RoleApp.Quaries.Models;
using SRMS.Core.Features.UnitMeasure.Quaries.Models;
using SRMS.Data.AppMetaData;
using SRMS.Data.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace SRMS.Api.Controllers
{

    [ApiController]

    public class RoleController : AppControllerBase
    {

        [SwaggerOperation(Summary = "اضافة دور ", OperationId = "AddRole")]
        [HttpPost(Router.RoleApp.Create)]
        [HasPermission(Permissions.ROLE_CREATE)]
        public async Task<IActionResult> Create([FromBody] AddRoleCommand command)
        {
            var response = await Mediator.Send(command);
            return NewResult(response);
        }

        [SwaggerOperation(Summary = "تعديل دور", OperationId = "EditRole")]
        [HttpPost(Router.RoleApp.Edit)]
        [HasPermission(Permissions.ROLE_EDIT)]
        public async Task<IActionResult> Edit([FromBody] EditRoleCommand command)
        {
            var response = await Mediator.Send(command);
            return NewResult(response);
        }

        [SwaggerOperation(Summary = "حذف دور ", OperationId = "DeleteRole")]
        [HttpDelete(Router.RoleApp.Delete)]
        [HasPermission(Permissions.ROLE_DELETE)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var response = await Mediator.Send(new DeleteRoleCommand(id));
            return NewResult(response);
        }



        /// <summary>
        /// Get Unit Of Measure with Pagination
        /// </summary>
        /// 

        [HttpGet(Router.RoleApp.Pagination)]
        [HasPermission(Permissions.ROLE_VIEW)]
        public async Task<IActionResult> GetRolePagination([FromQuery] GetRolePaginationQuery query)
        {
            var result = await Mediator.Send(query);
            return Ok(result);
        }


        [SwaggerOperation(Summary = "ارجاع قائمة الأدوار ", OperationId = "GetRolesList")]
        [HttpGet(Router.RoleApp.RoleList)]
        [HasPermission(Permissions.ROLE_VIEW)]
        public async Task<IActionResult> GetRoleList()
        {
            var response = await Mediator.Send(new GetRolesListQuery());
            return NewResult(response);
        }


        [SwaggerOperation(Summary = " id ارجاع دور بواسطة ال ", OperationId = "GetRoleById")]
        [HttpGet(Router.RoleApp.GetRoleById)]
        [HasPermission(Permissions.ROLE_VIEW)]
        public async Task<IActionResult> GetRoleById([FromRoute] int id)
        {
            var response = await Mediator.Send(new GetRoleByIdQuery(id));
            return NewResult(response);
        }


        [SwaggerOperation(Summary = " جلب صلاحيات الاستخدام للأدوار", OperationId = "ManageRolePermissions")]
        [HttpGet(Router.RoleApp.ManageRolePermissions)]
        [HasPermission(Permissions.ROLE_PERMISSION_MANAGE)]
        public async Task<IActionResult> ManageRolePermissions([FromRoute] int Id)
        {
            var response = await Mediator.Send(new ManageRolePermissionsQuery(Id));
            return NewResult(response);
        }


        [SwaggerOperation(Summary = " تعديل صلاحيات  الاستخدام للأدوار", OperationId = "UpdateRolePermissions")]
        [HttpPut(Router.RoleApp.UpdateRolePermissions)]
        [HasPermission(Permissions.ROLE_PERMISSION_UPDATE)]
        public async Task<IActionResult> UpdateRolePermissions([FromBody] UpdateRolePermissionsCommand command)
        {
            var response = await Mediator.Send(command);
            return NewResult(response);
        }
    }
}
