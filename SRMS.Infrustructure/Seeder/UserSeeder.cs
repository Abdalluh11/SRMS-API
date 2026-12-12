using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SRMS.Data.Entities;
using SRMS.Data.Entities.Identity;
using SRMS.Data.Enums;
using SRMS.Infrustructure.Context;

namespace SRMS.Infrustructure.Seeder
{
    public static class UserSeeder
    {
        public static async Task SeedAsync(RoleManager<Role> roleManager,UserManager<User> _userManager, SRMSDbContext context)
        {


            var rolesCount = await roleManager.Roles.CountAsync();
            if (rolesCount <= 0)
            {

                await roleManager.CreateAsync(new Role()
                {
                    Name = "Admin"
                });
                await roleManager.CreateAsync(new Role()
                {
                    Name = "User"
                });
            }

            if (await roleManager.FindByNameAsync("Session") is null)
            {
                await roleManager.CreateAsync(new Role()
                {
                    Name = "Session"
                });
            }

            var usersCount = await _userManager.Users.CountAsync();

            if (usersCount <= 0)
            {
                var defaultuser = new User()
                {
                    UserName = "admin",
                    Email = "admin@project.com",
                    PhoneNumber = "123456",
                    EmailConfirmed = true,
                    PhoneNumberConfirmed = true
                };
                await _userManager.CreateAsync(defaultuser, "M123_m");
                await _userManager.AddToRoleAsync(defaultuser, "Admin");
                await context.SaveChangesAsync();
            }

                // Seed Role Permissions
                var adminRole = await roleManager.FindByNameAsync("Admin");

                if (adminRole != null)
                {
                    // Get Permission without Permission.None

                    var permissions = Enum.GetValues<Permissions>().Where(p => p != Permissions.None);
                    foreach (var permission in permissions)
                    {
                        if(!context.RolePermissions.Any(rp =>rp.RoleId == adminRole.Id && rp.Permission == permission))
                        {
                            context.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, Permission = permission });
                        }

                    }

                    await context.SaveChangesAsync();
                }

            }
        }
    }
