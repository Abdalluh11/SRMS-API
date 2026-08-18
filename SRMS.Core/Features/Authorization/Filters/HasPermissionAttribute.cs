using Microsoft.AspNetCore.Authorization;
using SRMS.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Features.Authorization.Filters
{
    public class HasPermissionAttribute: AuthorizeAttribute
    {
        public HasPermissionAttribute(Permissions permissions) : base(permissions.ToString()) { }
    }
}
