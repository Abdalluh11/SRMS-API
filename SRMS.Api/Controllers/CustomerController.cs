using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.CustomerCore.Queries.Models;
using SRMS.Core.Features.EmployeeCore.Queries.Models;

namespace SRMS.Api.Controllers
{
  
    [ApiController]
    public class CustomerController : AppControllerBase
    {


        [HttpGet("/Customer")]
        public async Task<IActionResult> GetAllCustomer()
        {
            var query = new GetAllCustomerQuery();
            var result = await Mediator.Send(query);

            return NewResult(result);
        }
    }
}
