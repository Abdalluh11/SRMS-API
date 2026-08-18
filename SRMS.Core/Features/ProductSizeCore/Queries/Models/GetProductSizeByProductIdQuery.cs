using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.ProductSizeCore.Queries.Results;
using SRMS.Data.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.ProductSizeCore.Queries.Models
{
    public class GetProductSizeByProductIdQuery: IRequest<Response<ProductSizeResponse>>
    {
        public GetProductSizeByProductIdQuery(int productId)
        {
            ProductId = productId;
        }

        public int ProductId { get; set; }
    }
}
