using Microsoft.EntityFrameworkCore;
using SRMS.Data.Entities;
using SRMS.Data.Enums;
using SRMS.Infrustructure.Abstracts;
using SRMS.Service.Abstracts;
namespace SRMS.Service.Implementations
{
    public class AccountService : IAccountService
    {
        #region Fields
        private readonly IAccountRepository _accountRepository;

        #endregion

        #region Constructor
        public AccountService(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }


        #endregion

        #region Handle Functions
        public async Task<List<Account>> GetAccountListAsync()
        {
            return await _accountRepository.GetListAsync();
        }

        public IAccountRepository Get_accountRepository()
        {
            return _accountRepository;
        }

        public async Task<Account> GetAccountByIDAsync(int id)
        {
            var account = _accountRepository.GetTableNoTracking().Where(x => x.Id.Equals(id)).FirstOrDefaultAsync();
            return await account ?? new Account();
        }

        public async Task<string> AddAsync(Account account)
        {
            // Added Account
            await _accountRepository.AddAsync(account);
            return "Sucess";
        }

        public async Task<bool> IsNameExits(string name)
        {
            // check if the name Exist or not
            var accountResult = await _accountRepository.GetTableNoTracking().Where(x => x.Name.Equals(name)).FirstOrDefaultAsync();
            if (accountResult == null) return false;
            return true;
        }


        public async Task<string> EditAsync(Account account)
        {
            await _accountRepository.UpdateAsync(account);
            return "Success";
        }

        public async Task<string> DeleteAsync(Account account)
        {
            var trans = _accountRepository.BeginTransaction();
            try
            {
                await _accountRepository.DeleteAsync(account);
                await trans.CommitAsync();
                return "Success";
            }
            catch (Exception)
            {
                await trans.RollbackAsync();

                return "Falied";
            }
        }

        public IQueryable<Account> FilterAccountPaginatedQuerable(AccountOrderingEnum orderingEnum, string search)
        {

            var querable = _accountRepository.GetTableNoTracking().AsQueryable();
            if (search != null)
            {

                querable = querable.Where(x => x.Name.Contains(search) || x.Type.Contains(search));
            }

            switch (orderingEnum)
            {
                case AccountOrderingEnum.AccountId:
                    querable = querable.OrderBy(x => x.Id);
                    break;
                case AccountOrderingEnum.ParentAccountId:
                    querable = querable.OrderBy(x => x.ParentAccountId);
                    break;
                case AccountOrderingEnum.Balance:
                    querable = querable.OrderBy(x => x.Balance);
                    break;
                case AccountOrderingEnum.Name:
                    querable = querable.OrderBy(x => x.Name);
                    break;
                case AccountOrderingEnum.Type:
                    querable = querable.OrderBy(x => x.Type);
                    break;
                case AccountOrderingEnum.CreatedAt:
                    querable = querable.OrderBy(x => x.CreatedAt);
                    break;

            }

            return querable;
        }



        public async Task<bool> IsNameArExistExcludeSelf(string nameAr, int id)
        {
            //Check if the name is Exist Or not
            var account = await _accountRepository.GetTableNoTracking().Where(x => x.Name.Equals(nameAr) & !x.Id.Equals(id)).FirstOrDefaultAsync();
            if (account == null) return false;
            return true;
        }

     

      




        #endregion
    }
}
