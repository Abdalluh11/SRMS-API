using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.EmployeeCore.Queries.Models;
using SRMS.Core.Features.KitchenCore.Queries.Models;

namespace SRMS.Api.Controllers
{
  
    [ApiController]
    public class KitchenController : AppControllerBase
    {


        [HttpGet("/Kitchen")]
        public async Task<IActionResult> GetAllKitchen()
        {
            var query = new GetAllKitchenQuery();
            var result = await Mediator.Send(query);

            return NewResult(result);
        }
    }
}
