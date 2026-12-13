using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Infrustructure.InfrustructureBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Infrustructure.Abstracts
{
    public interface IBankRepository : IBaseEntityGenericRepositoryAsync<Bank>
    {
        Task<List<BankDto>> GetBanksListAsync();
        Task<List<BankDto>> GetActiveBanksForMenuOrderAsync();
        IQueryable<BankDto> GetQueryable();
        public Task<List<BankDto>> GetBankByIDAsync(int id);
    }
}
