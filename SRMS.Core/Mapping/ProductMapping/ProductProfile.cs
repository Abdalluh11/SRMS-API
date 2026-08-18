using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Mapping.ProductMapping
{
    public partial class ProductProfile : Profile
    {

        public ProductProfile() {
            GetProductByDepartmentQueryMapping();
        }
      
    }
}
