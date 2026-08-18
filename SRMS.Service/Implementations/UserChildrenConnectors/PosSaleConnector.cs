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
    public class PosSaleConnector(IPosSaleRepository posSaleRepository, IAccountRepository accountRepository) : IUserConnector
    {
        private readonly IPosSaleRepository _posSaleRepository = posSaleRepository;
        private readonly IAccountRepository _accountRepository = accountRepository;

        public async Task<string> AddAsync(UserDTOs user, int userId)
        {
            if (user.UserType == "PosSale")
            {
                PosSale posSale = new PosSale();
                posSale.Id = userId;

                if (user.PaymentMethodId != null)
                {
                    posSale.PaymentMethodId = (int)user.PaymentMethodId;
                }

                // Create Account for PosSale
                Account account = new Account
                {
                    ParentAccountId = null,
                    Balance = 0,
                    Name = "Pos Sale" + userId,
                    Type = "Sub"
                };

                var result = await _accountRepository.AddAsync(account);
                if (result != null)
                {
                    posSale.AccountId = result.Id;
                }

                if (user.Description != null)
                {
                    posSale.Description = user.Description;
                }

                if (user.PartyTypePos != null)
                {
                    posSale.Type = user.PartyTypePos;
                    if (posSale.Type == "online")
                    {
                        user.IsActive = false;  
                    }
                }

                var resultPosSale = await _posSaleRepository.AddAsync(posSale);  

                if (resultPosSale != null)
                {
                    return "Success"; 
                }
            }

            return "Failed";
        }

        public Task<string> DeleteAsync(int userId)
        {
            throw new NotImplementedException();
        }

        public Task<string> EditAsync(UserDTOs user)
        {
            throw new NotImplementedException();
        }

        public Task<string> EditAsync(UserDTOs oldUser, UserDTOs newUser)
        {
            throw new NotImplementedException();
        }

        public Task<UserDTOs> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<UserDTOs>> GetListAsync(string type)
        {
            throw new NotImplementedException();
        }
    }
}