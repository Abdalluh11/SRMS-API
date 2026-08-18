using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SRMS.Api.Controllers
{
    //[Route("/Api/v1/me")]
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
               
                    permissions = new[]
                    {
                    "create_student",
                    "edit_student",
                    "delete_student",
                    "create_teacher",
                    "edit_teacher"
                }
                };

                return Ok(user);
            }
     }
    

}
