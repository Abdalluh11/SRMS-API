using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.EmployeeCore.Queries.Models;
using SRMS.Core.Features.SessionCore.Queries.Models;

namespace SRMS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessionController : AppControllerBase
    {


        [HttpGet("/Session")]
        public async Task<IActionResult> GetAllSession()
        {
            var query = new GetAllSessionQuery();
            var result = await Mediator.Send(query);

            return NewResult(result);
        }
    }
}
