using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Data.DTOs
{
    public class UnitMeasureDtos
    {
           public int? Id { get; set; }
            public string Name { get; set; } = string.Empty;
            // public bool? IsActive { get; set; }
            public string symbol { get; set; } = string.Empty;

        
    }
}
