using SRMS.Data.DTOs;
using SRMS.Data.Entities.Identity;
using SRMS.Data.Requests;
using SRMS.Data.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Abstracts
{
    public interface IPartyService 
    {
        public Task<string> AddAsync(UserDTOs user, int userId);
            //public Task<string> AddAsync(string name);
            //public Task<bool> IsExistByName(string name);
            //public Task<string> EditAsync(EditRoleRequest request);
            //public Task<string> DeleteAsync(int roleId);
            //public Task<bool> IsExistById(int roleId);
            //public Task<List<Role>> GetList();
            //public Task<Role> GetById(int id);

        //public Task<Role> GetByName(string roleName);

        //public IQueryable<Role> GetQueryable();
        }
    }



