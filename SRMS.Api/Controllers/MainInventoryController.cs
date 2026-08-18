using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.EmployeeCore.Queries.Models;
using SRMS.Core.Features.MainInventoryCore.Queries.Models;

namespace SRMS.Api.Controllers
{
   
    [ApiController]
    public class MainInventoryController : AppControllerBase
    {

        [HttpGet("/MainInventory")]
        public async Task<IActionResult> GetAllMainInventory()
        {
            var query = new GetAllMainInventoryQuery();
            var result = await Mediator.Send(query);
            return NewResult(result);
        }

    }
}
