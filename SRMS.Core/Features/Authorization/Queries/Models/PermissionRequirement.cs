using Microsoft.AspNetCore.Authorization;
using SRMS.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.Authorization.Queries.Models
{
    public class PermissionRequirement: IAuthorizationRequirement
    {
        public Permissions Permission { get; }
        public PermissionRequirement(Permissions permission)
        {
            Permission = permission;
        }
    }
}
