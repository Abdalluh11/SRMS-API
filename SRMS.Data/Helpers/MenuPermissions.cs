using SRMS.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Data.Helpers
{
    public class MenuPermissions : IMenuPermissions
    {
        public List<string>? Only { get; set; }
        public List<string>? Except { get; set; }
    }
}
