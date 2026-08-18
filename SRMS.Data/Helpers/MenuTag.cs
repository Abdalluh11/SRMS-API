using SRMS.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Data.Helpers
{
    public class MenuTag : IMenuTag
    {
        public string Color { get ; set ; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }
}
