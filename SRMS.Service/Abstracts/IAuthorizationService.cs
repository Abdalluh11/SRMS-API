//using SRMS.Data.Entities.Identity;
//using SRMS.Data.Requests;
//using SRMS.Data.Results;
//namespace SRMS.Service.Abstracts
//{
//    public interface IAuthorizationService
//    {
//        public Task<string> AddRoleAsync(string roleName);
//        public Task<bool> IsRoleExistByName(string roleName);
//        public Task<string> EditRoleAsync(EditRoleRequest request);
//        public Task<string> DeleteRoleAsync(int roleId);
//        public Task<bool> IsRoleExistById(int roleId);
//        public Task<List<Role>> GetRolesList();
//        public Task<Role> GetRoleById(int id);
//        //public Task<ManageUserRolesResult> ManageUserRolesData(User user);
//        //public Task<string> UpdateUserRoles(UpdateUserRolesRequest request);
//        //public Task<ManageClaimsResult> ManageUserClaimData(User user);
//        //public Task<string> UpdateUserClaims(UpdateClaimRequest request);

//        public Task<ManageClaimsResult> ManageRoleClaimData(Role role);
//        public Task<string> UpdateRoleClaims(UpdateClaimRequest request);
//    }
//}
