using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using SRMS.Core.Features.Authorization.Queries.Models;
using SRMS.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.Authorization
{
    public class PermissionPolicyProvider : DefaultAuthorizationPolicyProvider
    {

        public PermissionPolicyProvider(IOptions<AuthorizationOptions> options) : base(options) { }

        public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
        {
            var policy = await base.GetPolicyAsync(policyName);

            if (policy != null)
            {
                return policy;
            }

            if (Enum.TryParse<Permissions>(policyName, out var permission))
            {
                return new AuthorizationPolicyBuilder()
                    .AddRequirements(new PermissionRequirement(permission))
                    .Build();
            }

            return null;
        }
    }

}
