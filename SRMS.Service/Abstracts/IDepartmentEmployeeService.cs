
using SRMS.Data.Entities;
using SRMS.Service.Enums;
namespace SRMS.Service.Abstracts
{
    public interface IDepartmentEmployeeService
    {
        //public Task<string> AddAsync(UserDTOs user, int userId);
        public Task<List<DepartmentEmployee>> GetListAsync();
        //public Task<DepartmentEmployee> Get_ByNameAsync(string name);
        public Task<DepartmentEmployee?> Get_ByIdAsync(int id);
        public Task<string> AddAsync(DepartmentEmployee dept);
        public Task<bool> IsNameExits(string name);
        //public Task<bool> IsNameArExistExcludeSelf(string nameAr, int id);
        public Task<string> EditAsync(DepartmentEmployee dept);
        public Task<string> DeleteAsync(DepartmentEmployee dept);
        public Task<bool> ExistsByIdAsync(int id);
        public Task<DepartmentEmployeeOperationResult> DeleteByIdAsync(int id);
        public Task<DepartmentEmployeeOperationResult> AssignEmployeeToDepartmentAsync(int employeeId, int departmentId);

        //public Task<string> DeleteByNameAsync(string name);
        public IQueryable<DepartmentEmployee> GetQueryable();
    }
}
