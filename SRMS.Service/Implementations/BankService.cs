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
            using var transaction = _systemRepositoryManager.bankRepository.BeginTransaction();
            try
            {
                var paymentMethod = await _systemRepositoryManager.paymentMethodRepository.AddAsync(new PaymentMethod
                {
                    Name = bankDto.Name ?? string.Empty,
                    ImageUrl = bankDto.Image ?? string.Empty
                });
                var account = await _systemRepositoryManager.accountRepository.AddAsync(new Account
                {
                    ParentAccountId = null,
                    Balance = 0,
                    Name = bankDto.Name ?? string.Empty,
                    Type = "Sub"
                });
                var bank = await _systemRepositoryManager.bankRepository.AddAsync(new Bank
                {
                    PaymentMethodId = paymentMethod.Id,
                    SecretKey = bankDto.SecretKey ?? string.Empty,
                    AccountNumberBank = account.Id.ToString(),
                    Balance = 0
                });
                var posSale = await _systemRepositoryManager.posSaleRepository.AddAsync(new PosSale
                {
                    PaymentMethodId = paymentMethod.Id,
                    AccountId = account.Id,
                    Description = string.IsNullOrWhiteSpace(bankDto.Name) ? $"Bank {bank.Id}" : bankDto.Name.Trim(),
                    Type = "online"
                });

                if (paymentMethod.Id <= 0 || account.Id <= 0 || bank.Id <= 0 || posSale.Id <= 0)
                {
                    await transaction.RollbackAsync();
                    return "Failed";
                }

                await transaction.CommitAsync();
                return "Success";
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<string> DeleteAsync(BankDto bank)
        {
            using var trans = _systemRepositoryManager.bankRepository.BeginTransaction();
            try
            {
                if (bank.BankId == null || bank.PaymentMethodId == null || bank.AccountNumberBank == null)
                    return "Failed";
                if (!await _systemRepositoryManager.paymentMethodRepository.ExistsIdAsync(bank.PaymentMethodId.Value) ||
                    !await _systemRepositoryManager.bankRepository.ExistsIdAsync(bank.BankId.Value))
                    return "Failed";

                var posSale = _systemRepositoryManager.posSaleRepository.GetTableNoTracking()
                    .FirstOrDefault(item => item.PaymentMethodId == bank.PaymentMethodId.Value);
                if (posSale != null)
                {
                    var isInUse = _systemRepositoryManager.posCashierRepository.GetTableNoTracking().Any(item => item.PosId == posSale.Id) ||
                                  _systemRepositoryManager.orderPayViaRepository.GetTableNoTracking().Any(item => item.PosId == posSale.Id);
                    if (isInUse || !await _systemRepositoryManager.posSaleRepository.DeleteByIdAsync(posSale.Id))
                        return "Failed";
                }

                if (!int.TryParse(bank.AccountNumberBank, out var accountId) ||
                    !await _systemRepositoryManager.accountRepository.DeleteByIdAsync(accountId) ||
                    !await _systemRepositoryManager.paymentMethodRepository.DeleteByIdAsync(bank.PaymentMethodId.Value) ||
                    !await _systemRepositoryManager.bankRepository.DeleteByIdAsync(bank.BankId.Value))
                    return "Failed";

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
