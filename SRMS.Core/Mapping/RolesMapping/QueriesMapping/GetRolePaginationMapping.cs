using SRMS.Core.Features.RoleApp.Quaries.Results;
using SRMS.Data.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Mapping.RolesMapping
{
    public partial class RoleProfile
    {
        public void GetRolePaginationMapping()
        {
            CreateMap<Role, GetRolePaginationResponse>();

        }
    }
}
