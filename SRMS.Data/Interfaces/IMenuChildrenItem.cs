using SRMS.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Data.Interfaces
{
    public interface IMenuChildrenItem
    {
        public string Route { get; set; }
        public string Name { get; set; } 

        // link | sub | extLink | extTabLink
        public MenuType Type { get; set; }

        public List<IMenuChildrenItem>? Children { get; set; }
        public IMenuPermissions? Permissions { get; set; }
    }


}
