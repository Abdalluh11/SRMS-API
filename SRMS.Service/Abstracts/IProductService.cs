using SRMS.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Abstracts
{
    public interface IProductService
    {
        public Task<string> AddAsync(Product product);
        public Task<List<Product>> GetProductByDepartment(int id);
        public IQueryable<Product> GetUOMQueryable();
    }
}
