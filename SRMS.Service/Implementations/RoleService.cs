using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SRMS.Data.DTOs;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Data.Enums;
using SRMS.Data.Helpers;
using SRMS.Data.Requests;
using SRMS.Data.Results;
using SRMS.Infrustructure.Context;
using SRMS.Service.Abstracts;
using System.Data;
using System.Security;
using System.Security.Claims;
namespace SRMS.Service.Implementations
{

    public class RoleService(RoleManager<Role> roleManager,
                                UserManager<User> userManager,
                                SRMSDbContext dbContext) : IRoleService
    {
        #region Fields
        private readonly RoleManager<Role> _roleManager = roleManager;
        private readonly UserManager<User> _userManager = userManager;
        private readonly SRMSDbContext _dbContext = dbContext;

        #endregion
        #region Constructors


        #endregion

        #region handle Functions
        public async Task<string> AddRoleAsync(string roleName)
        {
            var identityRole = new Role();
            identityRole.Name = roleName;
            var result = await _roleManager.CreateAsync(identityRole);
            if (result.Succeeded)
                return "Success";
            return "Failed";
        }

        public async Task<bool> IsRoleExistByName(string roleName)
        {
            //var role=await _roleManager.FindByNameAsync(roleName);
            //if(role == null) return false;
            //return true;
            return await _roleManager.RoleExistsAsync(roleName);
        }


        public async Task<string> EditRoleAsync(EditRoleRequest request)
        {
            //check role is exist or not
            var role = await _roleManager.FindByIdAsync(request.Id.ToString());
            if (role == null)
                return "notFound";
            role.Name = request.Name;
            var result = await _roleManager.UpdateAsync(role);
            if (result.Succeeded) return "Success";
            var errors = string.Join("-", result.Errors);
            return errors;
        }

        public async Task<string> DeleteRoleAsync(int roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId.ToString());
            if (role == null) return "NotFound";

            //Chech if user has this role or not
            var users = await _userManager.GetUsersInRoleAsync(role.Name!);
            //return exception 
            if (users != null && users.Count() > 0) return "Used";
            //delete
            var result = await _roleManager.DeleteAsync(role);
            //success
            if (result.Succeeded) return "Success";
            //problem
            var errors = string.Join("-", result.Errors);
            return errors;
        }

        public async Task<bool> IsRoleExistById(int roleId)
        {
            var role = await _roleManager.FindByIdAsync(roleId.ToString());
            if (role == null) return false;
            else return true;
        }

        public async Task<List<Role>> GetRolesList()
        {
            return await _roleManager.Roles.ToListAsync();
        }

        public async Task<Role> GetRoleById(int id)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString());
            return role!;
        }

        //public async Task<ManageClaimsResult> ManageRoleClaimData(Role role)
        //{
        //    var response = new ManageClaimsResult();
        //    var rolecliamsList = new List<ManageClaim>();
        //    response.Id = role.Id;

        //    //Get Role Claime
        //    var roleClaims = await _roleManager.GetClaimsAsync(role); //edit
        //                                                              //create edit get print
        //    foreach (var claim in ClaimsStore.claims)
        //    {
        //        var roleclaim = new ManageClaim();
        //        roleclaim.Type = claim.Type;
        //        if (roleClaims.Any(x => x.Type == claim.Type))
        //        {
        //            roleclaim.Value = true;
        //        }
        //        else
        //        {
        //            roleclaim.Value = false;
        //        }
        //        rolecliamsList.Add(roleclaim);
        //    }
        //    response.ResultClaims = rolecliamsList;
        //    //return Result
        //    return response;
        //}

        // update Role Claims



        public async Task<ManagePermissionsResult> ManageRolePermissionData(Role role)
        {

            // defining the response empty entity
            var response = new ManagePermissionsResult();
            var rolecliamsList = new List<ManagePermission>();
            response.Id = role.Id;

            if (role != null)
            {
                // Get Permission without Permission.None
                var permissions = Enum.GetValues<Permissions>().Where(p => p != Permissions.None);

                // Get RolePermission rows for the role
                var rolePermission = _dbContext.RolePermissions.Where(rp => rp.RoleId == role.Id);

                foreach (var permission in permissions)
                {
                    var roleclaim = new ManagePermission();
                    roleclaim.Type = permission.ToString();

                    if (rolePermission.Any(x => x.Permission == permission))
                    {
                        roleclaim.Value = true;
                    }
                    else
                    {
                        roleclaim.Value = false;
                    }
                    rolecliamsList.Add(roleclaim);
                }

                response.ResultPermissions = rolecliamsList;
            }

            return response;
        }


        //public async Task<string> UpdateRoleClaims(UpdateClaimRequest request)
        //{
        //    var transact = await _dbContext.Database.BeginTransactionAsync();
        //    try
        //    {
        //        var role = await _roleManager.FindByIdAsync(request.Id.ToString());
        //        if (role == null)
        //        {
        //            return "roleIsNull";
        //        }
        //        //remove old Claims
        //        var roleOldClaims = await _roleManager.GetClaimsAsync(role);

        //        foreach (var claim in roleOldClaims)
        //        {
        //            var succes = await _roleManager.RemoveClaimAsync(role, claim);
        //            if (!succes.Succeeded) return "FailedToRemoveOldClaims";
        //        }

        //        var claimsAdd = request.RequestClaims.Where(x => x.Value == true).Select(x => new Claim(x.Type, x.Value.ToString()));

        //        foreach (var claim in claimsAdd)
        //        {
        //            var succes = await _roleManager.AddClaimAsync(role, claim);
        //            if (!succes.Succeeded) return "FailedToAddNewClaims";
        //        }

        //        await transact.CommitAsync();
        //        return "Success";
        //    }
        //    catch (Exception)
        //    {
        //        await transact.RollbackAsync();
        //        return "FailedToUpdateClaims";
        //    }
        //}
        //public async Task<string> UpdateRoleClaims(UpdateClaimRequest request)
        //{
        //    var transact = await _dbContext.Database.BeginTransactionAsync();
        //    try
        //    {

        //        // check if role is found
        //        var role = await _roleManager.FindByIdAsync(request.Id.ToString());

        //        if (role == null)
        //        {
        //            return "roleIsNull";
        //        }


        //        // Get RolePermission rows for the role
        //        var roleOldPermission = _dbContext.RolePermissions.ExecuteDeleteAsync .Where(rp => rp.RoleId == role.Id);

        //        //var roleOldClaims = await _roleManager.GetClaimsAsync(role);
        //        //foreach (var claim in roleOldClaims)
        //        //{
        //        //    var succes = await _roleManager.RemoveClaimAsync(role, claim);
        //        //    if (!succes.Succeeded) return "FailedToRemoveOldClaims";
        //        //}

        //        var claimsAdd = request.RequestClaims.Where(x => x.Value == true).Select(x => new Claim(x.Type, x.Value.ToString()));

        //        foreach (var claim in claimsAdd)
        //        {
        //            var succes = await _roleManager.AddClaimAsync(role, claim);
        //            if (!succes.Succeeded) return "FailedToAddNewClaims";
        //        }

        //        await transact.CommitAsync();
        //        return "Success";
        //    }
        //    catch (Exception)
        //    {
        //        await transact.RollbackAsync();
        //        return "FailedToUpdateClaims";
        //    }
        //}


        /// <summary>
        /// تحديث صلاحيات الدور.
        /// </summary>
        /// <param name="request">
        /// يحتوي على معرف الدور والصلاحيات الجديدة.
        /// </param>
        /// <returns>
        /// يعيد نتيجة العملية.
        /// </returns>
        public async Task<string> UpdateRolePermissions(UpdatePermissionRequest request)
        {
            await using var transaction =
                await _dbContext.Database.BeginTransactionAsync();

            try
            {
                var role = await _roleManager.FindByIdAsync(request.Id.ToString());

                if (role == null)
                    return "roleIsNull";

                // حذف الصلاحيات القديمة
                var oldPermissions = await _dbContext.RolePermissions
                    .Where(x => x.RoleId == role.Id)
                    .ToListAsync();

                _dbContext.RolePermissions.RemoveRange(oldPermissions);

                // إضافة الصلاحيات الجديدة
               
                var newPermissions = request.RequestPermissions
                            .Where(x => x.Value)
                            .Select(x =>
                            {
                                if (!Enum.TryParse<Permissions>(x.Type, out var permission))
                                    throw new Exception($"Invalid Permission: {x.Type}");

                                return new RolePermission
                                {
                                    RoleId = role.Id,
                                    Permission = Enum.Parse<Permissions>(x.Type)
                                };
                            })
                            .ToList();
                await _dbContext.RolePermissions.AddRangeAsync(newPermissions);

                await _dbContext.SaveChangesAsync();

                await transaction.CommitAsync();

                return "Success";
            }
            catch
            {
                await transaction.RollbackAsync();
                return "FailedToUpdatePermissions";
            }
        }


        public async Task<Role> GetRoleByName(string roleName)
        {
            var role = await _roleManager.FindByNameAsync(roleName);
            return role!;
        }

        public IQueryable<Role> GetRoleQueryable()
        {
            return _roleManager.Roles.AsNoTracking();
        }



        // my permission 
        //public async Task<List<RoleDto>> GetAllRolesAsync()
        //{
        //    return await _dbContext.Roles.OrderBy(r => new RoleDto
        //    {
        //        Id = r.Id,
        //        Name = r.Name,
        //        CreatedAt = r.CreatedAt
        //    });
        //}

        public async Task<List<RoleDto>> GetAllRolesAsync()
        {
            return await _dbContext.Roles
                .OrderBy(r => r.Name)
                .Select(r => new RoleDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();
        }
        public Task<RoleWithPermissionsDto> GetRoleWithPermissionsAsync(int roleId)
        {
            throw new NotImplementedException();
        }

        public Task<RoleDto> CreateRoleAsync(string name, string? description)
        {
            throw new NotImplementedException();
        }

        public Task DeleteRoleasync(int roleId)
        {
            throw new NotImplementedException();
        }

      

        public Task<List<PermissionCategoryDto>> GetPermissionCategoriesAsync()
        {
            throw new NotImplementedException();
        }


        //public async Task<(List<Claim> validClaims, List<Claim> invalidClaims)> CheckRoleClaimsAsync(Role role)
        //{
        //    if (role == null) throw new ArgumentNullException(nameof(Role));

        //    var roleClaims = await _roleManager.GetClaimsAsync(role);
        //    var validClaims = roleClaims.Where(c =>
        //     _allSystemClaims.Contains(c.Type)).ToList();
        //    var invalidClaims = roleClaims.Where(c =>
        //      !_allSystemClaims.Contains(c.Type)).ToList();

        //    return (validClaims, invalidClaims);
        //}

        //public async Task<bool> checkClaims(List<UpdateClaim> claimsUser , List<Claim> claimSystem)
        //{


        //    foreach (var claim in ClaimsStore.claims)
        //    {
        //        var roleclaim = new UpdateClaim();
        //        roleclaim.Type = claim.Type;
        //        if (roleClaims.Any(x => x.Type == claim.Type))
        //        {
        //            roleclaim.Value = true;
        //        }
        //        else
        //        {
        //            roleclaim.Value = false;
        //        }
        //        rolecliamsList.Add(roleclaim);
        //    }
        //    response.ResultClaims = rolecliamsList;
        //    var validClaims = roleClaims.Where(c =>
        //    _allSystemClaims.Contains(c.Type)).ToList();
        //}

        #endregion

    }


}