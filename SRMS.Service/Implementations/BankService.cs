using Microsoft.AspNetCore.Http;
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
    public class BankService : IBankService
    {

        #region Fields
        private readonly ISystemRepositoryManager _systemRepositoryManager;

        #endregion

        #region Constructor
        public BankService(ISystemRepositoryManager systemRepositoryManager)
        {
            _systemRepositoryManager = systemRepositoryManager;
        }





        

        #endregion
        public async Task<string> AddAsync(BankDto bankDto)
        {
        

        PaymentMethod paymentMethod = new PaymentMethod();
            if(bankDto.Name != null)
                    paymentMethod.Name = bankDto.Name;
            if (bankDto.Image != null)
            {
                paymentMethod.ImageUrl = bankDto.Image;
            }

            bankDto.PaymentMethodId = paymentMethod.Id;

            var resultPaymentMethod = await _systemRepositoryManager.paymentMethodRepository.AddAsync(paymentMethod);
            if (resultPaymentMethod == null) return "Failed";

            //public string SecretKey { get; set; } = string.Empty;
            //public decimal Balance { get; set; }
            //public string AccountNumberBank { get; set; } = string.Empty;
            // public int bankId 

            Account account = new Account();
            var resultAccount = await _systemRepositoryManager.accountRepository.AddAsync(account);
            if (resultAccount == null) return "Failed";

            Bank bank = new Bank();
            bank.PaymentMethodId = resultPaymentMethod.Id;
            bank.SecretKey = bankDto.SecretKey ?? string.Empty;
            bank.AccountNumberBank = resultAccount.Id.ToString();
            bank.Balance = 0;

            var resultBank = await _systemRepositoryManager.bankRepository.AddAsync(bank);
            if (resultBank == null) return "Failed";

            return "Success";
        }

        public async Task<string> DeleteAsync(BankDto bank)
        {
            var trans = _systemRepositoryManager.bankRepository.BeginTransaction();
            bool valid = false;
            try
            {
                // check if bank.id  Or PaymentMethodId is null
                if ((bank.BankId == null) || (bank.PaymentMethodId == null) || (bank.AccountNumberBank == null)) return "Failed";

                // check find the bank.id in paymentmethod table
                valid = await _systemRepositoryManager.paymentMethodRepository.ExistsIdAsync((int) bank.PaymentMethodId);
                if (valid)
                {
                    // check find the bank.id in bank table
                    valid = await _systemRepositoryManager.bankRepository.ExistsIdAsync((int)bank.BankId);
                }

                // if not find in paymentMethod table OR bank table return Failed
                if (!valid) return "Failed";


                var resultAccount = await _systemRepositoryManager.accountRepository.DeleteByIdAsync(int.Parse(bank.AccountNumberBank));
                if (!resultAccount) return "Failed";
               
                var resultPayment = await _systemRepositoryManager.paymentMethodRepository.DeleteByIdAsync((int) bank.PaymentMethodId);
                if (!resultPayment) return "Failed";


                var resultBank = await _systemRepositoryManager.bankRepository.DeleteByIdAsync((int) bank.BankId);
                if (!resultBank) return "Failed";

                await trans.CommitAsync();
                return "Success";
            }
            catch (Exception)
            {
                await trans.RollbackAsync();
                return "Falied";
            }
        }

        public async Task<string> EditAsync(BankDto bankDto)
        {
            // check if bank.id  Or PaymentMethodId is null
            if (!((bankDto.BankId == null) || (bankDto.PaymentMethodId == null) || (bankDto.AccountNumberBank == null)))
            {
                var paymentMethod = await _systemRepositoryManager.paymentMethodRepository.GetByIdAsync( (int)bankDto.PaymentMethodId );
                if (paymentMethod == null) return "Failed";
                paymentMethod.Name = bankDto.Name ?? paymentMethod.Name;
                paymentMethod.ImageUrl = bankDto.Image ?? paymentMethod.ImageUrl;


                var bank = await _systemRepositoryManager.bankRepository.GetByIdAsync((int)bankDto.BankId);
                if (bank == null) return "Failed";
                bank.Balance = bankDto.Balance ?? bank.Balance;
                bank.AccountNumberBank = string.IsNullOrEmpty(bankDto.AccountNumberBank) ?  bank.AccountNumberBank : bankDto.AccountNumberBank;
                bank.SecretKey = bankDto.SecretKey ?? bank.SecretKey;

                
                await _systemRepositoryManager.paymentMethodRepository.UpdateAsync(paymentMethod);
                await _systemRepositoryManager.bankRepository.UpdateAsync(bank);

                return "Success";

            }

            else
            {
                return "Failed";
            }


        }

        public async Task<bool> ExistsByIdAsync(int id)
        {
            return await _systemRepositoryManager.bankRepository.ExistsIdAsync(id);
        }

        public async Task<List<BankDto>> GetBankByIDAsync(int id)
        {
            //var bank = _systemRepositoryManager.bankRepository.GetTableNoTracking().Where(x => x.Id.Equals(id)).FirstOrDefault();

            //return await Task.FromResult(bank);

            List<BankDto> bank = await _systemRepositoryManager.bankRepository.GetBankByIDAsync(id);

            return bank;

        }

        public async Task<List<BankDto>> GetBankListAsync()
        {
            return await _systemRepositoryManager.bankRepository.GetBanksListAsync();
        }

        public IQueryable<BankDto> GetQueryable()
        {
            return _systemRepositoryManager.bankRepository.GetQueryable();
        }

        public Task<bool> IsNameExits(string name)
        {
            throw new NotImplementedException();
        }
    }
}
