using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Abstracts
{
    public interface IBankService
    {
        public Task<string> AddAsync(BankDto bankDto);
        public Task<List<BankDto>> GetBankListAsync();
        public Task<List<BankDto>> GetBankByIDAsync(int id);
        
        public Task<bool> IsNameExits(string name);
        //public Task<bool> IsNameArExistExcludeSelf(string nameAr, int id);
        public Task<string> EditAsync(BankDto bank);
        public Task<string> DeleteAsync(BankDto bank);
        public IQueryable<BankDto> GetQueryable();
        public Task<bool> ExistsByIdAsync(int id);

        //public IQueryable<Bank> FilterBankPaginatedQuerable(AccountOrderingEnum orderingEnum, string search);


    }
}
