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

namespace SRMS.Service.Implementations
{
    public class ProductService(IProductRepository productRepository) : IProductService
    {

        #region Fields

        private readonly IProductRepository _productRepository = productRepository;

        #endregion
        public async Task<string> AddAsync(Product product)
        {
            // Added Account
            await _productRepository.AddAsync(product);
            return "Success";
        }


        public async Task<List<Product>> GetListAsync()
        {
            return await _productRepository.GetListAsync();
        }


        public async Task<List<Product>> GetProductByDepartment(int id)
        {
          var result =   await _productRepository.GetTableNoTracking().Where(x => x.KitchenDepartmentId == id).ToListAsync();
          return result;
           
        }


        public IQueryable<Product> GetUOMQueryable()
        {
            return _productRepository.GetTableNoTracking();
        }



    }
}
