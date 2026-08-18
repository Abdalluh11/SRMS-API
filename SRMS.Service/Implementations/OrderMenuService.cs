using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Service.Abstracts;

namespace SRMS.Service.Implementations
{
    public class OrderMenuService : IOrderMenuService
    {
        public Task<string> AddAsync(List<ProductMenuOrderDto> orderItems)
        {
            throw new NotImplementedException();
        }

        public Task<string> DeleteAsync(OrderMenu orderMenu)
        {
            throw new NotImplementedException();
        }

        public Task<string> EditAsync(OrderMenu orderMenu)
        {
            throw new NotImplementedException();
        }

        public Task<OrderMenu> GetAccountByIDAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<OrderMenu>> GetAccountListAsync()
        {
            throw new NotImplementedException();
        }

        public Task<OrderMenu> GetByIDAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<OrderMenu>> GetListAsync()
        {
            throw new NotImplementedException();
        }

        public Task<bool> IsNameArExistExcludeSelf(string nameAr, int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> IsNameExits(string name)
        {
            throw new NotImplementedException();
        }
    }
}
