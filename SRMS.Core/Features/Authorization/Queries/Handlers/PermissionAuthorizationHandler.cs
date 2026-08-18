using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SRMS.Core.Features.Authorization.Queries.Models;
using SRMS.Infrustructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.Authorization.Queries.Handlers
{
    public class PermissionAuthorizationHandler: AuthorizationHandler<PermissionRequirement>
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;
        public PermissionAuthorizationHandler(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            if(context.User == null)
            {
                return;
            }

            using var scope = _serviceScopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<SRMSDbContext>();

            var roleNames = context.User.FindAll(ClaimTypes.Role).Select(x => x.Value.ToString());

            if (!roleNames.Any())
            {
                return;

            }

            var roleIds = await dbContext.RolesApp
                .Where(r => roleNames.Contains(r.Name!))
                .Select(r => r.Id)
                .ToListAsync();

            var hasPermission = await dbContext.RolePermissions
                .AnyAsync(rp => roleIds.Contains(rp.RoleId) && rp.Permission == requirement.Permission);

            if (hasPermission)
            {
                context.Succeed(requirement);
            }
        }
    }
}
