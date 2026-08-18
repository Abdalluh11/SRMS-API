using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.ApplicationUser.Queries.Results
{
    public class UserViewResponse
    {
        public int? UserId { get; set; }
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public bool IsActive { get; set; } = true;
        public string? SystemUser { get; set; }

    }
}
