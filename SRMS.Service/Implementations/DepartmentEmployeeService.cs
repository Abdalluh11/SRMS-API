using Microsoft.EntityFrameworkCore;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Abstracts;
using SRMS.Service.Abstracts;
using SRMS.Service.Enums;

namespace SRMS.Service.Implementations
{
    public class DepartmentEmployeeService(
        IDepartmentEmployeeRepository departmentEmployeeRepository,
        IEmployeeRepository employeeRepository) : IDepartmentEmployeeService
    {
        private readonly IDepartmentEmployeeRepository _departmentEmployeeRepository = departmentEmployeeRepository;
        private readonly IEmployeeRepository _employeeRepository = employeeRepository;

        public async Task<string> AddAsync(DepartmentEmployee dept)
        {
            var result = await _departmentEmployeeRepository.AddAsync(dept);
            return result is not null ? "Success" : "Failed";
        }

        public async Task<string> DeleteAsync(DepartmentEmployee dept)
        {
            await using var transaction = _departmentEmployeeRepository.BeginTransaction();
            try
            {
                await _departmentEmployeeRepository.DeleteAsync(dept);
                await transaction.CommitAsync();
                return "Success";
            }
            catch
            {
                await transaction.RollbackAsync();
                return "Failed";
            }
        }

        public async Task<DepartmentEmployeeOperationResult> DeleteByIdAsync(int id)
        {
            if (id <= 0)
                return DepartmentEmployeeOperationResult.NotFound;

            await using var transaction = await _departmentEmployeeRepository.BeginSerializableTransactionAsync();
            try
            {
                var department = await _departmentEmployeeRepository.GetByIdAsync(id);
                if (department is null)
                {
                    await transaction.RollbackAsync();
                    return DepartmentEmployeeOperationResult.NotFound;
                }

                var hasEmployees = await _employeeRepository.GetTableNoTracking()
                    .AnyAsync(employee => employee.DepartmentId == id);
                if (hasEmployees)
                {
                    await transaction.RollbackAsync();
                    return DepartmentEmployeeOperationResult.HasAssignedEmployees;
                }

                var deleted = await _departmentEmployeeRepository.DeleteByIdAsync(id);
                if (!deleted)
                {
                    await transaction.RollbackAsync();
                    return DepartmentEmployeeOperationResult.NotFound;
                }

                await transaction.CommitAsync();
                return DepartmentEmployeeOperationResult.Success;
            }
            catch
            {
                await transaction.RollbackAsync();
                return DepartmentEmployeeOperationResult.Failed;
            }
        }

        public async Task<DepartmentEmployeeOperationResult> AssignEmployeeToDepartmentAsync(int employeeId, int departmentId)
        {
            await using var transaction = await _departmentEmployeeRepository.BeginSerializableTransactionAsync();
            try
            {
                if (employeeId <= 0)
                {
                    await transaction.RollbackAsync();
                    return DepartmentEmployeeOperationResult.EmployeeNotFound;
                }

                if (departmentId <= 0 || !await _departmentEmployeeRepository.ExistsIdAsync(departmentId))
                {
                    await transaction.RollbackAsync();
                    return DepartmentEmployeeOperationResult.DepartmentNotFound;
                }

                var employee = await _employeeRepository.GetEmployeeByUserId(employeeId);
                if (employee is null)
                {
                    await transaction.RollbackAsync();
                    return DepartmentEmployeeOperationResult.EmployeeNotFound;
                }

                if (employee.DepartmentId != departmentId)
                {
                    employee.DepartmentId = departmentId;
                    await _employeeRepository.UpdateAsync(employee);
                }

                await transaction.CommitAsync();
                return DepartmentEmployeeOperationResult.Success;
            }
            catch
            {
                await transaction.RollbackAsync();
                return DepartmentEmployeeOperationResult.Failed;
            }
        }

        public async Task<string> EditAsync(DepartmentEmployee dept)
        {
            var existingDepartment = await _departmentEmployeeRepository.GetByIdAsync(dept.Id);
            if (existingDepartment is null)
                return "notFound";

            existingDepartment.Name = dept.Name.Trim();
            await _departmentEmployeeRepository.UpdateAsync(existingDepartment);
            return "Success";
        }

        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await _departmentEmployeeRepository.ExistsIdAsync(id);
        }

        public async Task<List<DepartmentEmployee>> GetListAsync()
        {
            return await _departmentEmployeeRepository.GetListAsync();
        }

        public IQueryable<DepartmentEmployee> GetQueryable()
        {
            return _departmentEmployeeRepository.GetTableNoTracking();
        }

        public async Task<DepartmentEmployee?> Get_ByIdAsync(int id)
        {
            return await _departmentEmployeeRepository.GetTableNoTracking()
                .FirstOrDefaultAsync(department => department.Id == id);
        }

        public async Task<bool> IsNameExits(string name)
        {
            var normalizedName = name.Trim().ToLower();
            return await _departmentEmployeeRepository.GetTableNoTracking()
                .AnyAsync(department => department.Name.ToLower() == normalizedName);
        }
    }
}
