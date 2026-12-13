using Microsoft.EntityFrameworkCore;
using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Infrustructure.Abstracts;
using SRMS.Infrustructure.Context;
using SRMS.Infrustructure.InfrustructureBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Infrustructure.Repositories
{
    public class BankRepository : BaseEntityGenericRepositoryAsync<Bank>, IBankRepository
    {
        #region Fields
        private readonly SRMSDbContext _srmsDbContext;
        #endregion

        #region Constructor
        public BankRepository(SRMSDbContext dbContext) : base(dbContext)
        {
            _srmsDbContext = dbContext;
        }

        public async Task<List<BankDto>> GetBankByIDAsync(int id)
        {
            return await (from b in _srmsDbContext.Banks
                                            join p in _srmsDbContext.PaymentMethods
                                               on b.PaymentMethodId equals p.Id
                                            select new BankDto
                                            {
                                                BankId = b.Id,
                                                SecretKey = b.SecretKey,
                                                Balance = b.Balance,
                                                AccountNumberBank = b.AccountNumberBank,
                                                PaymentMethodId = b.PaymentMethodId,
                                                Image = p.ImageUrl,
                                                Name = p.Name
                                            }
                         ).Where(b => b.BankId == id).ToListAsync();
        }


        #endregion
        public async Task<List<BankDto>> GetBanksListAsync()
        {
            return await( from b in _srmsDbContext.Banks
                         join p in _srmsDbContext.PaymentMethods
                            on b.PaymentMethodId equals p.Id
                         select new BankDto
                         {
                             BankId = b.Id,
                             SecretKey = b.SecretKey,
                             Balance = b.Balance,
                             AccountNumberBank = b.AccountNumberBank,
                             PaymentMethodId = b.PaymentMethodId,
                             Image = p.ImageUrl,
                             Name = p.Name
                         }
                         ).ToListAsync();

       }

        public async Task<List<BankDto>> GetActiveBanksForMenuOrderAsync()
        {
            return await (from bank in _srmsDbContext.Banks
                          join paymentMethod in _srmsDbContext.PaymentMethods
                              on bank.PaymentMethodId equals paymentMethod.Id
                          where !bank.IsDeleted && !paymentMethod.IsDeleted
                          select new BankDto
                          {
                              BankId = bank.Id,
                              SecretKey = bank.SecretKey,
                              Balance = bank.Balance,
                              AccountNumberBank = bank.AccountNumberBank,
                              PaymentMethodId = bank.PaymentMethodId,
                              Image = paymentMethod.ImageUrl,
                              Name = paymentMethod.Name
                          }).ToListAsync();
        }

        public IQueryable<BankDto> GetQueryable()
        {
            return from b in _srmsDbContext.Banks
                   join p in _srmsDbContext.PaymentMethods
                      on b.PaymentMethodId equals p.Id
                   select new BankDto
                   {
                       BankId = b.Id,
                       SecretKey = b.SecretKey,
                       Balance = b.Balance,
                       AccountNumberBank = b.AccountNumberBank,
                       PaymentMethodId = b.PaymentMethodId,
                       Image = p.ImageUrl,
                       Name = p.Name
                   };
                          
        }
    }
}


