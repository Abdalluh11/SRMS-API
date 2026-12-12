using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.ProductSizeCore.Queries.Results
{
    public class ProductSizeResponse
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string SizeName { get; set; } = string.Empty;
        public int QuantityInUnit { get; set; }
        public decimal? BasePrice { get; set; }
        public decimal CostOfGoods { get; set; }
        public string Description { get; set; } = string.Empty;
   
    }
}
