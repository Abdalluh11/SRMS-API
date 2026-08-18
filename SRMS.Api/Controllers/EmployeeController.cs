using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.EmployeeCore.Queries.Models;
using SRMS.Core.Features.UnitMeasure.Quaries.Models;

namespace SRMS.Api.Controllers
{
  
    [ApiController]
    public class EmployeeController : AppControllerBase
    {

        [HttpGet("/Employee")]
        public async Task<IActionResult> GetAllEmployee()
        {
            var query = new GetAllEmployeeQuery();
            var result = await Mediator.Send(query);

            return NewResult(result);
        }
    }
}
