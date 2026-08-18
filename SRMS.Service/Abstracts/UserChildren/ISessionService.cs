using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Abstracts
{
    public interface ISessionService
    {
        public  Task<string> AddAsync(UserDTOs user, int userId);
        //public Task<List<Session>> GetListAsync();
        //public Task<Session> GetUOM_ByNameAsync(string name);
        //public Task<Session?> GetUOM_ByIdAsync(int id);
        //public Task<string> AddAsync(Session U_O_M);
        //public Task<bool> IsNameExits(string name);
        ////public Task<bool> IsNameArExistExcludeSelf(string nameAr, int id);
        //public Task<string> EditAsync(Session U_O_M);
        //public Task<string> DeleteAsync(Session U_O_M);
        //public Task<bool> ExistsByIdAsync(int id);
        //public Task<string> DeleteByIdAsync(int id);
        //public Task<bool> IsSymbolExits(string symbol);


        //public Task<string> DeleteByNameAsync(string name);
        //public IQueryable<Session> GetUOMQueryable();
    }
}
