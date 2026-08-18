using SRMS.Data.Enums;
using SRMS.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Data.Helpers
{
    public class Menu : IMenu
    {
        public string Route { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        // link | sub | extLink | extTabLink
        public MenuType Type { get; set; } = MenuType.Link;

        public string Icon { get; set; } = string.Empty;
        public IMenuTag? Label { get; set; }
        public IMenuTag? Badge { get; set; }
        public List<IMenuChildrenItem>? Children { get; set; } = new();
        public IMenuPermissions? Permissions { get; set; }
    }

}
