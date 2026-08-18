using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Data.Requests
{
    public class EditUnitOfMeasureRequest
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
