using SRMS.Data.DTOs;
using SRMS.Data.Entities.ViewModels;
using SRMS.Infrustructure.InfrustructureBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Infrustructure.Abstracts
{
    public interface IUserPartyDetailsRepository : IGenericRepositoryAsync<UserPartyDetails>
    {
        Task<List<UserRespone>> GetAllAsync();
        //Task<UserPartyDetails?> GetByIdAsync(string userId);
        //Task<List<UserPartyDetails>> GetEmployeesAsync();
        //Task<List<UserPartyDetails>> GetCustomersAsync();
        //Task<List<UserPartyDetails>> GetSuppliersAsync();
        //Task<List<UserPartyDetails>> SearchAsync(string search);
    }
}
