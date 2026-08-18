using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SRMS.Core.Features.Authorization.Filters;
using SRMS.Data.Enums;

namespace SRMS.Api.Controllers.testController
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {

        [HttpGet]
        [HasPermission(Permissions.USER_VIEW)]
        public IActionResult Get()
        {
            return Ok(new[] { "User 1", "User 2" });
        }

        [HttpPost]
        [HasPermission(Permissions.USER_CREATE)]
        public IActionResult Create()
        {
            return Ok("User Created Sucessfully");
        }
    }
}
