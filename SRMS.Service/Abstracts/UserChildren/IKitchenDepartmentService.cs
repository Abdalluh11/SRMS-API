using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Abstracts
{
    public interface IKitchenDepartmentService 
    {
        public Task<string> AddAsync(UserDTOs user, int userId);
        public Task<List<KitchenDepartment>> GetListAsync();

        public Task<KitchenDepartment> GetKitchenDepartmentByNameAsync(string name);
        public Task<bool> IsDepartmentKitchenExits(User user);
        //public Task<DepartmentEmployee> Get_ByNameAsync(string name);
        //public Task<DepartmentEmployee?> Get_ByIdAsync(int id);
        //public Task<string> AddAsync(DepartmentEmployee dept);
        //public Task<bool> IsNameExits(string name);
        ////public Task<bool> IsNameArExistExcludeSelf(string nameAr, int id);
        //public Task<string> EditAsync(DepartmentEmployee dept);
        //public Task<string> DeleteAsync(DepartmentEmployee dept);
        //public Task<bool> ExistsByIdAsync(int id);
        //public Task<string> DeleteByIdAsync(int id);

        //public Task<string> DeleteByNameAsync(string name);
        //public IQueryable<DepartmentEmployee> GetQueryable();
    }
}
