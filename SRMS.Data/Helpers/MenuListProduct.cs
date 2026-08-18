using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Data.Helpers
{
    public  class KitchenDepartmentList
    {

    }

    public class KitchenDeptProduct
    {
        public string Name { get; set; } = string.Empty;
        public MenuListProduct[] MenuListProducts { get; set; } = [];


    }
    public class MenuListProduct
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int KitchenDepartmentId { get; set; }
        public IFormFile ImageFile { get; set; } = null!;

     
    }

    public class ProductList
    {

    }
}
