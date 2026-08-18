using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.Authorization.Filters;
using SRMS.Core.Features.DepartmentEmployeeCore.Commands.Models;
using SRMS.Core.Features.RoleApp.Commands.Models;
using SRMS.Core.Features.UnitMeasure.Commands.Models;
using SRMS.Core.Features.UnitMeasure.Quaries.Models;
//using SRMS.Core.Features.Authorization.Commands.Models;
//using SRMS.Core.Features.Authorization.Quaries.Models;
using SRMS.Data.Entities;
using SRMS.Data.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace SRMS.API.Controllers
{
    [ApiController]
    //[Route("Api/v1/[controller]")]
    public class UnitOfMeasureController : AppControllerBase
    {

        [SwaggerOperation(Summary = "اضافة وحدة قياس  ", OperationId = "AddUnitMeasure")]
        [HttpPost("/UnitMeasure/Create")]

        public async Task<IActionResult> Create([FromBody] AddUnitOfMeasureCommand command)
        {
            var response = await Mediator.Send(command);
            return NewResult(response);
        }

        [SwaggerOperation(Summary = "تعديلس وحدة القياس  ", OperationId = "EditUnitOfMeasure")]
        [HttpPost("/UnitMeasure/Edit")]
        //[HasPermission(Permissions.DEPT_EMP_EDIT)]
        public async Task<IActionResult> Edit([FromBody] EditUnitOfMeasureCommand command)
        {
            var response = await Mediator.Send(command);
            return NewResult(response);
        }

        /// <summary>
        /// Get Unit Of Measure with Pagination
        /// </summary>
        /// 

        [HttpGet("/UnitMeasure/pagination")]
        public async Task<IActionResult> GetUnitOfMeasurePagination(
            [FromQuery] GetUnitOfMeasurePaginationQuery query)
        {
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        /// <summary>
        /// Get Unit Of Measure By Id
        /// </summary>
        [HttpGet("/UnitMeasure/GetUOM/{id}")]
        public async Task<IActionResult> GetUnitOfMeasureById([FromRoute] int id)
        {
            var query = new GetUnitOfMeasureByIdQuery(id);
            var result = await Mediator.Send(query);

            return NewResult(result);
        }


        /// <summary>
        /// Get Unit Of Measure By Id
        /// </summary>
        [HttpGet("/UnitMeasure/GetAllUOM")]
        public async Task<IActionResult> GetUnitOfMeasureById()
        {
            var query = new GetAllUnitOfMeasureQuery();
            var result = await Mediator.Send(query);

            return NewResult(result);
        }


        [SwaggerOperation(Summary = "حذف وحدة ", OperationId = "DeleteRole")]
        [HttpDelete("/UnitMeasure/Delete/{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var response = await Mediator.Send(new DeleteUnitOfMeasureCommand(id));
            return NewResult(response);
        }



        //[SwaggerOperation(Summary = "حذف وحدة ", OperationId = "DeleteUnitOfMeasure")]
        //[HttpDelete("/UnitOfMeasure/Delete/{name}")]
        //public async Task<IActionResult> Delete([FromRoute]  string name)
        //{
        //    var response = await Mediator.Send(new DeleteUnitOfMeasureCommand(name));
        //    return NewResult(response);
        //}

        //[HttpGet("/Api/v1/UnitOfMeasure/GetAll")]
        //public IActionResult GetAll()
        //{
        //    var units = new List<UnitOfMeasureRequest>
        //    {

        //    };

        //    return Ok(units);
        //}



    }
}

