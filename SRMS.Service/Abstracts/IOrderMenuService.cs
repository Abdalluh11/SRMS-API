using SRMS.Data.DTOs;
using SRMS.Data.Entities;

namespace SRMS.Service.Abstracts
{
    public interface IOrderMenuService
    {
        public Task<List<OrderMenu>> GetListAsync();
        public Task<OrderMenu> GetByIDAsync(int id);
        public Task<string> AddAsync(List<ProductMenuOrderDto> orderItems);
        public Task<bool> IsNameExits(string name);
        public Task<bool> IsNameArExistExcludeSelf(string nameAr, int id);
        public Task<string> EditAsync(OrderMenu orderMenu);
        public Task<string> DeleteAsync(OrderMenu orderMenu);


    }
}
