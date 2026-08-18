using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.KitchenCore.Queries.Responses
{
    public class GetAllKitchenResponse
    {

        // 1. AspNetUsers
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string userType { get; set; } = string.Empty;
        public bool? IsActive { get; set; }

        // 2. Role
        public string? RoleName { get; set; }


        // 13. Kitchen
        public int? InvenKitchen { get; set; }
        public int? managedKitchen { get; set; }
        public string? DescKitchen { get; set; }
    }
}
