using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Data.DTOs
{
    public class PosSaleDto : PaymentMethodDto
    {

        // posSale attribute
        public string? Description { get; set; } = string.Empty;
        public string? Type { get; set; } = string.Empty;
    }
}
