using SRMS.Data.Entities;
using SRMS.Data.Enums;

namespace SRMS.Service.Abstracts
{
    public interface IAccountService
    {
        public Task<List<Account>> GetAccountListAsync();
        public Task<Account> GetAccountByIDAsync(int id);
        public Task<string> AddAsync(Account account);
        public Task<bool> IsNameExits(string name);
        //public Task<bool> IsNameArExistExcludeSelf(string nameAr, int id);
        public Task<string> EditAsync(Account account);
        public Task<string> DeleteAsync(Account account);
        public IQueryable<Account> FilterAccountPaginatedQuerable(AccountOrderingEnum orderingEnum, string search);

    }


}
