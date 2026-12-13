using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using SRMS.Core.Resources;

namespace SRMS.Api.Controllers
{
    [ApiController]
    public class MenuController : ControllerBase
    {
        private readonly IStringLocalizer<SharedResources> _localizer;

        public MenuController(IStringLocalizer<SharedResources> localizer)
        {
            _localizer = localizer;
        }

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
                        route = "employee-meal",
                        name = _localizer[SharedResourcesKeys.EmployeeMeals].Value,
                        type = "link",
                        icon = "restaurant_menu"
                    },
                    new
                    {
                        route = "customers",
                        name = "العملاء",
                        type = "link",
                        icon = "people"
                    },
                    new
                    {
                        route = "testuser",
                        name = "مستخدمو النظام",
                        type = "link",
                        icon = "test"
                    },
                    new
                    {
                        route = "roles",
                        name = "الأدوار والصلاحيات",
                        type = "link",
                        icon = "admin_panel_settings"
                    },
                    new
                    {
                        route = "DepartmentEmployee",
                        name = "إدارة أقسام الموظفين",
                        type = "link",
                        icon = "department"
                    },
                    new
                    {

                        route = "departmentemployeecrud",
                        name = "إدارة الأقسام",
                        type = "link",
                        icon = "dept"
                    },
                      new
                    {
                        route = "kitchen",
                        name = "ادارة المطبخ",
                        type = "link",
                        icon = "kitchen"
                    },
                    new
                    {

                        route = "bank",
                        name = "البنوك",
                        type = "link",
                        icon = "bank"
                    },
                    new
                    {
                        route = "unitmeasure",
                        name = "وحدات القياس",
                        type = "link",
                        icon = "bank"
                    },
                    new
                    {
                        route = "dashboard",
                        name = "لوحة المعلومات",
                        type = "link",
                        icon = "dashboard"
                    },
                    new
                    {
                        route = "products",
                        name = _localizer[SharedResourcesKeys.Products].Value,
                        type = "link",
                        icon = "inventory_2"
                    },
                    new
                    {
                        route = "sessions",
                        name = _localizer[SharedResourcesKeys.Sessions].Value,
                        type = "link",
                        icon = "event_seat"
                    },
                    new
                    {
                        route = "inventory",
                        name = "المخزون",
                        type = "link",
                        icon = "warehouse"
                    },
                    new
                    {
                        route = "suppliers",
                        name = "suppliers",
                        type = "link",
                        icon = "local_shipping"
                    },
                    new
                    {
                        route = "orders",
                        name = "الطلبات",
                        type = "link",
                        icon = "receipt_long"
                    },
                    new
                    {
                        route = "menu-order",
                        name = _localizer[SharedResourcesKeys.MenuOrder].Value,
                        type = "link",
                        icon = "point_of_sale"
                    },
                    new
                    {
                        route = "kitchen",
                        name = "شاشة المطبخ",
                        type = "link",
                        icon = "soup_kitchen"
                    },
                    new
                    {
                        route = "kitchen-departments",
                        name = _localizer[SharedResourcesKeys.KitchenDepartments].Value,
                        type = "link",
                        icon = "restaurant"
                    }
                }
            };

            return Ok(menu);
        }
    }
}
