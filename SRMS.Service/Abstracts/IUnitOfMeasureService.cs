using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Data.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Abstracts
{
    public interface IUnitOfMeasureService
    {

        public Task<List<UnitOfMeasure>> GetUOMListAsync();
        public Task<UnitOfMeasure?> GetUOM_ByNameAsync(string name);
        public Task<UnitOfMeasure?> GetUOM_ByIdAsync(int id);
        public Task<string> AddAsync(UnitOfMeasure U_O_M);
        public Task<bool> IsNameExits(string name);
        //public Task<bool> IsNameArExistExcludeSelf(string nameAr, int id);
        public Task<string> EditAsync(UnitOfMeasure U_O_M);
        public Task<string> DeleteAsync(UnitOfMeasure U_O_M);
        public Task<bool> ExistsByIdAsync(int id);
        public Task<string> DeleteByIdAsync(int id);
        public Task<bool> IsSymbolExits(string symbol);


        public Task<string> DeleteByNameAsync(string name);
        public IQueryable<UnitOfMeasure> GetUOMQueryable();
    }
}
