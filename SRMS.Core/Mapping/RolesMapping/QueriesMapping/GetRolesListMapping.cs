using SRMS.Core.Features.RoleApp.Quaries.Results;
using SRMS.Data.Entities.Identity;

namespace SRMS.Core.Mapping.RolesMapping
{
    public partial class RoleProfile
    {
        public void GetRolesListMapping()
        {

            CreateMap<Role, GetRolesListResult>();
        }
    }
}
