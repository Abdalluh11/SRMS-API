using Microsoft.AspNetCore.Mvc;

namespace SRMS.Api.Controllers
{
    [ApiController]
    public class MeController : ControllerBase
    {
        [HttpGet("/me")]
        public IActionResult GetUser()
        {
            var user = new
            {
                id = 1,
                name = "Abdullah",
                email = "abdullah@example.com",
                avatar = "http://localhost:5172/profile/Ahmed.jpg",
                permissions = Array.Empty<string>()
            };

            return Ok(user);
        }
    }
}
