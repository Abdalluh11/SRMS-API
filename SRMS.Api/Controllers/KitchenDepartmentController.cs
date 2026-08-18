using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.EmployeeCore.Queries.Models;
using SRMS.Core.Features.KitchenDepartmentCore.Queries.Models;

namespace SRMS.Api.Controllers
{
  
    [ApiController]
    public class KitchenDepartmentController : AppControllerBase
    {


        [HttpGet("/KitchenDepartment")]
        public async Task<IActionResult> GetAllKitchenDepartment()
        {
            var query = new GetAllKitchenDepartmentQuery();
            var result = await Mediator.Send(query);

            return NewResult(result);
        }
    }
}
