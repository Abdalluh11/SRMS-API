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
        public int QuantityInUnit { get; set; }
        public decimal? BasePrice { get; set; }
        public string Description { get; set; } = string.Empty;
   
    }
}
