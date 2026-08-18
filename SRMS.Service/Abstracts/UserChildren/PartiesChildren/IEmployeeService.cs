using SRMS.Data.Entities;

namespace SRMS.Service.Abstracts
{
    public interface IEmployeeService
    {

        public Task<List<Employee>> GetEmployeeListAsync();
        public Task<Employee> GetEmployeeByIDAsync(int id);
        public Task<string> AddAsync(Employee employee);
        //public Task<bool> IsNameExits(string name);
        //public Task<bool> IsNameArExistExcludeSelf(string nameAr, int id);
        public Task<string> EditAsync(Employee employee);
        public Task<string> DeleteAsync(Employee employee);
        //public IQueryable<Employee> FilterEmployeePaginatedQuerable(AccountOrderingEnum orderingEnum, string search);

    }
}
