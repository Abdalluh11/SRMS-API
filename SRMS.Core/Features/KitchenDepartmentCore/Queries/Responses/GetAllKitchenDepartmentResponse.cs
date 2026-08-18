using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.KitchenDepartmentCore.Queries.Responses
{
    public class GetAllKitchenDepartmentResponse
    {
        // 1. AspNetUsers
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string userType { get; set; } = string.Empty;
        public bool? IsActive { get; set; }

        // 2. Role
        public string? RoleName { get; set; }

          // 14. KitchenDepartment
            public int? InvenKitchenDept { get; set; }
            public string? NameKitchenDept { get; set; } 
            public int? KitchenId { get; set; }
    }
}
