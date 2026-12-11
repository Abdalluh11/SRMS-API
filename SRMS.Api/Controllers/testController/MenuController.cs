using Microsoft.AspNetCore.Mvc;

namespace SRMS.Api.Controllers
{
    [ApiController]
    public class MenuController : ControllerBase
    {
        [HttpGet("/me/menu")]
        public IActionResult GetMenu()
        {
            var menu = new
            {
                menu = new object[]
                {
                    new
                    {
                        route = "employees",
                        name = "الموظفون",
                        type = "link",
                        icon = "groups"
                    },
                    new
                    {
                        route = "testuser",
                        name = "testuser",
                        type = "link",
                        icon = "test"
                    },
                    new
                    {
                        route = "roles",
                        name = "roles",
                        type = "link",
                        icon = "admin_panel_settings"
                    },
                    new
                    {
                        route = "DepartmentEmployee",
                        name = "DepartmentEmployee",
                        type = "link",
                        icon = "department"
                    },
                    new
                    {
                        route = "departmentemp",
                        name = "departmentemp",
                        type = "link",
                        icon = "dept"
                    },
                    new
                    {
                        route = "departmentemployeecrud",
                        name = "departmentEmployeeCrud",
                        type = "link",
                        icon = "dept"
                    },
                    new
                    {
                        route = "bank",
                        name = "bank",
                        type = "link",
                        icon = "bank"
                    },
                    new
                    {
                        route = "unitmeasure",
                        name = "unitmeasure",
                        type = "link",
                        icon = "bank"
                    }
                }
            };

            return Ok(menu);
        }
    }
}
