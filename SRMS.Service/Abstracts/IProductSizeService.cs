using SRMS.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Abstracts
{
    public interface IProductSizeService
    {
        public Task<string> AddAsync(ProductSize productSize);
        public Task<bool> IsProductPriceExists(int productId, decimal priceBase);
        public Task<List<ProductSize>> GetProductSizeByProductId(int id);
    }
}
