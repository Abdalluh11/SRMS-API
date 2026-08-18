using Microsoft.EntityFrameworkCore;
using SRMS.Data.DTOs;
using SRMS.Data.Entities.ViewModels;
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
    public class UserPartyDetailsService(ISystemRepositoryManager systemRepositoryManager) : IUserPartyDetailsService
    {
        #region Fields
        private readonly ISystemRepositoryManager _systemRepositoryManager = systemRepositoryManager;

        #endregion
        public async Task<List<UserRespone>> GetAllAsync()
        {
          return await _systemRepositoryManager.userPartyDetailsRepository.GetAllAsync(); 
        }


        public IQueryable<UserPartyDetails> GetQueryable()
        {
            return _systemRepositoryManager.userPartyDetailsRepository.GetTableNoTracking();
        }

        public async Task<UserPartyDetails?> GetByIdAsync(string userId)
        {
             var user = _systemRepositoryManager.userPartyDetailsRepository.GetTableNoTracking().Where(x => x.UserId!.Equals(userId)).FirstOrDefault();

            return await Task.FromResult(user);
        }

        public async Task<List<UserPartyDetails>> GetCustomersAsync()
        {
            return await _systemRepositoryManager.userPartyDetailsRepository.GetTableNoTracking()
            .Where(x => x.CustomerId != null)
             .ToListAsync();
        }

        public async Task<List<UserPartyDetails>> GetEmployeesAsync()
        {
            return await _systemRepositoryManager.userPartyDetailsRepository.GetTableNoTracking().Where(x => x.EmployeeId != null).ToListAsync();
        }

        public async Task<List<UserPartyDetails>> GetSuppliersAsync()
        {
            return await _systemRepositoryManager.userPartyDetailsRepository.GetTableNoTracking()
            .Where(x => x.SupplierId != null)
            .ToListAsync();
        }

        //public async Task<List<UserPartyDetails>> SearchAsync(string search)
        //{
        //    if (string.IsNullOrWhiteSpace(search))
        //        return await GetAllAsync();

        //    search = search.Trim();

        //    return await _systemRepositoryManager.userPartyDetailsRepository.GetTableNoTracking()
        //         .Where(x =>
        //            x.UserName.Contains(search) ||
        //            x.Email.Contains(search) ||
        //            x.PhoneNumber.Contains(search) ||
        //            x.FullName.Contains(search) ||
        //            x.Phones.Contains(search))
        //        .ToListAsync();
        //}
    }
}
