using SRMS.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Data.Interfaces
{
    public interface IMenu
    {
        public string Route { get; set; }
        public string Name { get; set; } 

        // link | sub | extLink | extTabLink
        public MenuType Type { get; set; } 

        public string Icon { get; set; } 
        public IMenuTag? Label { get; set; }
        public IMenuTag? Badge { get; set; }
        public List<IMenuChildrenItem>? Children { get; set; }
        public IMenuPermissions? Permissions { get; set; }
    }
}
