using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Data.DTOs
{
    public class UpdateRolePermissionsDto
    {
        public int RoleId { get; set; }
        public List<int> PermissionValues { get; set; } = new();

    }
}
