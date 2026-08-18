using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.KitchenCore.Queries.Models;
using SRMS.Core.Features.PosSaleCore.Queries.Models;

namespace SRMS.Api.Controllers
{
  
    [ApiController]
    public class PosSaleController : AppControllerBase
    {
        [HttpGet("/PosSale")]
        public async Task<IActionResult> GetAllPosSale()
        {
            var query = new GetAllPosSaleQuery();
            var result = await Mediator.Send(query);

            return NewResult(result);
        }
    }
}
