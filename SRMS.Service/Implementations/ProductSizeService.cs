using Microsoft.EntityFrameworkCore;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Abstracts;
using SRMS.Infrustructure.Repositories;
using SRMS.Service.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Azure.Core.HttpHeader;

namespace SRMS.Service.Implementations
{
    public class ProductSizeService(IProductSizeRepository productSizeRepository) : IProductSizeService
    {

        #region Fields 
        private readonly IProductSizeRepository _productSizeRepository = productSizeRepository;
        #endregion

        public async Task<string> AddAsync(ProductSize productSize)
        {
            // Added Product Size
            await _productSizeRepository.AddAsync(productSize);
            return "Success";
        }




        public async Task<bool> IsProductPriceExists(int productId, decimal priceBase)
        {
            return await _productSizeRepository.GetTableNoTracking()
                .AnyAsync(x => x.ProductId == productId && x.BasePrice == priceBase);
        }


        public async Task<List<ProductSize>> GetProductSizeByProductId(int id)
        {
            var result = await _productSizeRepository.GetTableNoTracking().Where(x => x.ProductId == id).ToListAsync();
            return result;

        }
    }
}
