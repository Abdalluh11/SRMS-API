
using MediatR;
using SRMS.Core.Bases;
using SRMS.Data.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.ProductSizeCore.Commands.Models
{
    public class AddProductSizeCommand : IRequest<Response<string>>
    {
        public string SizeName { get; set; } = string.Empty;
        public int QuantityInUnit { get; set; }
        public decimal BasePrice { get; set; }
        public decimal CostOfGoods { get; set; }
        public string Description { get; set; } = string.Empty;
        public int ProductId { get; set; }
    }
}
