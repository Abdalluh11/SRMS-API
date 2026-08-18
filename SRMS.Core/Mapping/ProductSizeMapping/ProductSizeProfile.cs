using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Mapping.ProductSizeMapping
{
    public partial class ProductSizeProfile: Profile
    {
        public ProductSizeProfile()
        {
            GetProductSizeByProductIdQueryMapping();
        }
    }
}
