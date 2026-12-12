using MediatR;

using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.Authorization.Filters;
using SRMS.Core.Features.DepartmentEmployeeCore.Commands.Models;
using SRMS.Core.Features.DepartmentEmployeeCore.Queries.Models;
using SRMS.Data.AppMetaData;
using SRMS.Data.Enums;
using Swashbuckle.AspNetCore.Annotations;


namespace SRMS.Api.Controllers
{
   
    [ApiController]
    public class DepartmentEmployeeController : AppControllerBase
    {
       
        [HttpPost(Router.DepartmentEmployee.Create)]
        [HasPermission(Permissions.DEPT_EMP_CREATE)]
        public async Task<IActionResult> Create([FromBody] AddDepartmentEmployeeCommand command)
        {
            var response = await Mediator.Send(command);
            return NewResult(response);
        }


        [SwaggerOperation(Summary = "تعديل قسم الموظفين", OperationId = "EditDepartmentEmployee")]
        [HttpPost(Router.DepartmentEmployee.Edit)]
        [HasPermission(Permissions.DEPT_EMP_EDIT)]
        public async Task<IActionResult> Edit([FromBody] EditDepartmentEmployeeCommand command)
        {
            var response = await Mediator.Send(command);
            return NewResult(response);
        }


        [SwaggerOperation(Summary = "حذف قسم الموظفين ", OperationId = "DeleteDepartmentEmployeeId")]
        [HttpDelete(Router.DepartmentEmployee.Delete)]
        [HasPermission(Permissions.DEPT_EMP_DELETE)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var response = await Mediator.Send(new DeleteDepartmentEmployeeCommand(id));
            return NewResult(response);
        }

        /// <summary>
        /// Get Department Employee with Pagination
        /// </summary>

        [HttpGet(Router.DepartmentEmployee.Pagination)]
        [HasPermission(Permissions.DEPT_EMP_VIEW)]
        public async Task<IActionResult> GetDepartmentEmployeePagination(
            [FromQuery] GetDepartmentEmployeePaginationQuery query)
        {
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        ///// <summary>
        ///// Get Department Employee By Id
        ///// </summary>
        [HttpGet(Router.DepartmentEmployee.GetDeptEmpById)]
        [HasPermission(Permissions.DEPT_EMP_VIEW)]
        public async Task<IActionResult> GetDepartmentEmployeeById([FromRoute] int id)
        {
            var query = new GetDepartmentEmployeeByIdQuery(id);
            var result = await Mediator.Send(query);

            return NewResult(result);
        }


        ///// <summary>
        ///// Get All Department Employee 
        ///// </summary>
        [HttpGet(Router.DepartmentEmployee.AllDeptEmployee)]
        [HasPermission(Permissions.DEPT_EMP_VIEW)]
        public async Task<IActionResult> GetAllDepartmentEmployee()
        {
            var query = new GetAllDepartmentEmployeeQuery();
            var result = await Mediator.Send(query);

            return NewResult(result);
        }

        [HttpGet(Router.DepartmentEmployee.EmployeeAssignments)]
        [HasPermission(Permissions.DEPT_EMP_VIEW)]
        public async Task<IActionResult> GetEmployeeAssignments()
        {
            var result = await Mediator.Send(new GetDepartmentEmployeeAssignmentsQuery());
            return NewResult(result);
        }

        [HttpPut(Router.DepartmentEmployee.AssignEmployee)]
        [HasPermission(Permissions.DEPT_EMP_EDIT)]
        public async Task<IActionResult> AssignEmployeeToDepartment([FromBody] AssignEmployeeToDepartmentCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }


    }
}
