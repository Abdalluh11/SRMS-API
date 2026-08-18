using SRMS.Core.Features.ProductCore.Queries.Results;
using SRMS.Core.Features.ProductSizeCore.Queries.Models;
using SRMS.Core.Features.ProductSizeCore.Queries.Results;
using SRMS.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Mapping.ProductSizeMapping
{
    public partial class ProductSizeProfile
    {

        public void GetProductSizeByProductIdQueryMapping()
        {
            CreateMap<ProductSize, ProductSizeResponse>();
        }
    }

}
