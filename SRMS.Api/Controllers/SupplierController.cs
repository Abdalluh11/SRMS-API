using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.KitchenCore.Queries.Models;
using SRMS.Core.Features.SupplierCore.Queries.Models;

namespace SRMS.Api.Controllers
{
 
    [ApiController]
    public class SupplierController : AppControllerBase
    {
        [HttpGet("/Supplier")]
        public async Task<IActionResult> GetAllSupplier()
        {
            var query = new GetAllSupplierQuery();
            var result = await Mediator.Send(query);

            return NewResult(result);
        }
    }
}
