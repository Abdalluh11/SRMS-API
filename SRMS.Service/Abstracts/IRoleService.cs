using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Data.Requests;
using SRMS.Data.Results;
namespace SRMS.Service.Abstracts
{
    public interface IRoleService
    {
        public Task<string> AddRoleAsync(string roleName);
        public Task<bool> IsRoleExistByName(string roleName);
        public Task<string> EditRoleAsync(EditRoleRequest request);
        public Task<string> DeleteRoleAsync(int roleId);
        public Task<bool> IsRoleExistById(int roleId);
        public Task<List<Role>> GetRolesList();
        public Task<Role> GetRoleById(int id);
        public Task<ManagePermissionsResult> ManageRolePermissionData(Role role);
        public Task<string> UpdateRolePermissions(UpdatePermissionRequest request);
        public Task<Role> GetRoleByName(string roleName);

        public IQueryable<Role> GetRoleQueryable();

        // my permissions

        Task<List<RoleDto>> GetAllRolesAsync();
        Task<RoleWithPermissionsDto> GetRoleWithPermissionsAsync(int roleId);
        Task<RoleDto> CreateRoleAsync(string name, string? description);
        Task DeleteRoleasync(int roleId);
      
        Task<List<PermissionCategoryDto>> GetPermissionCategoriesAsync();


    }
}
