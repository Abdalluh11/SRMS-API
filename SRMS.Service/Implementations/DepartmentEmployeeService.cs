using Microsoft.EntityFrameworkCore;
using SRMS.Data.DTOs;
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
    public class DepartmentEmployeeService(IDepartmentEmployeeRepository departmentEmployeeRepository) : IDepartmentEmployeeService
    {

        private readonly IDepartmentEmployeeRepository _departmentEmployeeRepository = departmentEmployeeRepository;

        
        public async Task<string> AddAsync(DepartmentEmployee dept)
        {
            var result = await _departmentEmployeeRepository.AddAsync(dept);
            if (result != null)
                return "Success";
            return "Failed";
        }

       
        public async Task<string> DeleteAsync(DepartmentEmployee dept)
        {
            var trans = _departmentEmployeeRepository.BeginTransaction();
            try
            {
                await _departmentEmployeeRepository.DeleteAsync(dept);
                await trans.CommitAsync();
                return "Success";
            }
            catch (Exception)
            {
                await trans.RollbackAsync();

                return "Falied";
            }
        }

        public async Task<string> DeleteByIdAsync(int id)
        {
            var result = await _departmentEmployeeRepository.DeleteByIdAsync(id);

            if (result)
                return "Success";
            return "Failed";
        }

        //public async Task<string> DeleteByNameAsync(string name)
        //{
        //    var entity = await this.Get_ByNameAsync(name);
        //    if (entity == null) return "Falied";

        //    var trans = _departmentEmployeeRepository.BeginTransaction();
        //    try
        //    {
        //        await _departmentEmployeeRepository.DeleteAsync(entity);
        //        await trans.CommitAsync();
        //        return "Success";
        //    }
        //    catch (Exception)
        //    {
        //        await trans.RollbackAsync();

        //        return "Falied";
        //    }
        //}

        public async Task<string> EditAsync(DepartmentEmployee dept)
        {
            await _departmentEmployeeRepository.UpdateAsync(dept);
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
            var dept = _departmentEmployeeRepository.GetTableNoTracking().Where(x => x.Id.Equals(id)).FirstOrDefault();

            return await Task.FromResult(dept);
        }

        //public async Task<DepartmentEmployee?> Get_ByNameAsync(string name)
        //{
        //    var dept = _departmentEmployeeRepository.GetTableNoTracking().Where(x => x.Name.Equals(name)).FirstOrDefault();
        //    return await Task.FromResult(dept);
        //}

        public async Task<bool> IsNameExits(string name)
        {
            if (await _departmentEmployeeRepository.GetTableNoTracking().Where(x => x.Name.Equals(name)).FirstOrDefaultAsync() == null) return false;
            return true;
        }
    }
}
