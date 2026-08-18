using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Data.DTOs
{
    public class PermissionDto
    {
        public int Value { get; set; }
        public string Label { get; set; } = string.Empty;
    }

    public class PermissionCategoryDto
    {
        public string Category { get; set; } = string.Empty;
        public List<PermissionDto> Permissions { get; set; } = new();

    }
}
