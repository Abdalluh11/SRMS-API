//using Microsoft.CodeAnalysis;
//using SRMS.Data.Entities;
//using SRMS.Infrustructure.Abstracts;
//using SRMS.Infrustructure.Repositories;
//using SRMS.Service.Abstracts;

//namespace SRMS.Service.Implementations
//{
//    public class EmployeeService(IEmployeeRepository employeeRepository) : IEmployeeService
//    {


//        #region Fields
//        private readonly IEmployeeRepository _employeeRepository = employeeRepository;

//        #endregion
//        #region Constructor

//        #endregion


//        #region function

//        public async Task<string> AddAsync(Employee employee)
//        {
//            await _employeeRepository.AddAsync(employee);
//            return "Sucess";
//        }

//        public async Task<string> DeleteAsync(Employee employee)
//        {
//            var trans = _employeeRepository.BeginTransaction();
//            try
//            {
//                await _employeeRepository.DeleteAsync(employee);
//                await trans.CommitAsync();
//                return "Success";
//            }
//            catch (Exception)
//            {
//                await trans.RollbackAsync();

//                return "Falied";
//            }
//        }

//        public async Task<string> EditAsync(Employee employee)
//        {
//            await _employeeRepository.UpdateAsync(employee);
//            return "Success";
//        }

//        public async Task<Employee> GetEmployeeByIDAsync(int id)
//        {
//            var employee = _employeeRepository.GetTableNoTracking().Where(x => x.Id.Equals(id)).FirstOrDefault();
//            return await Task.FromResult(employee ?? new Employee());
//        }

//        public async Task<List<Employee>> GetEmployeeListAsync()
//        {
//            return await _employeeRepository.GetListAsync();
//        }

//        //public async Task<bool> IsNameExits(string name)
//        //{
//        //    if (await _employeeRepository.GetTableNoTracking().Where(x => x.emplo.Equals(name)).FirstOrDefaultAsync() == null) return false;
//        //    return true;
//        //}



//        #endregion
//    }
//}
