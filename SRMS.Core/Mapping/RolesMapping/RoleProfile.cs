using AutoMapper;

namespace SRMS.Core.Mapping.RolesMapping
{
    public partial class RoleProfile : Profile
    {
        public RoleProfile()
        {
            GetRolesListMapping();
            GetRoleByIdMapping();
            AddRoleMapping();
            GetRolePaginationMapping();
        }
    }
}
