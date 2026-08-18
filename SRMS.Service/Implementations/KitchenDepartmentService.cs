using Microsoft.AspNetCore.Identity;
using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Infrustructure.Abstracts;
using SRMS.Service.Abstracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Service.Implementations
{
    public class KitchenDepartmentService(IKitchenDepartmentRepository kitchenDepartmentRepository) : IKitchenDepartmentService
    {
       
        private readonly IKitchenDepartmentRepository _kitchenDepartmentRepository = kitchenDepartmentRepository;
        
        public Task<string> AddAsync(UserDTOs user, int userId)
        {
            throw new NotImplementedException();
        }

        public async Task<List<KitchenDepartment>> GetListAsync()
        {
            return await _kitchenDepartmentRepository.GetListAsync();
        }
        
        public async Task<KitchenDepartment> GetKitchenDepartmentByNameAsync(string name)
        {
            var kitchenDepartment = _kitchenDepartmentRepository.GetTableNoTracking().Where(x => x.Name.Equals(name)).FirstOrDefault();
            return await Task.FromResult(kitchenDepartment ?? new KitchenDepartment());
            
        }

        public async Task<bool> IsDepartmentKitchenExits(User user)
        {
            // check if the name Exist or not
            var Result = await _kitchenDepartmentRepository.ExistsIdAsync(user.Id);
            return Result;
        }

    }
}
