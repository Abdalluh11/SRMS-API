using AutoMapper;
using SRMS.Core.Features.ProductCore.Queries.Results;
using SRMS.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Mapping.ProductMapping
{


    public partial class ProductProfile
    {
        public void GetProductByDepartmentQueryMapping()
        {
            CreateMap<Product, GetProductByDepartmentResponse>();
        }

    }
}
