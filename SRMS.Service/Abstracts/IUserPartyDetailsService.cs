using SRMS.Data.DTOs;
using SRMS.Data.Entities.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Abstracts
{
    public interface IUserPartyDetailsService
    {
        Task<List<UserRespone>> GetAllAsync();
        Task<List<UserRespone>> GetEmployeesAsync();

        Task<UserPartyDetails?> GetByIdAsync(string userId);
      
        Task<List<UserPartyDetails>> GetCustomersAsync();
        Task<List<UserPartyDetails>> GetSuppliersAsync();
        //Task<List<UserPartyDetails>> SearchAsync(string search);
        IQueryable<UserPartyDetails> GetQueryable();
    }
}
