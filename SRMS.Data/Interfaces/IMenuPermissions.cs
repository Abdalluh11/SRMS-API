using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Data.Interfaces
{
    public interface IMenuPermissions
    {
        public List<string>? Only { get; set; }
        public List<string>? Except { get; set; }
    }


}
