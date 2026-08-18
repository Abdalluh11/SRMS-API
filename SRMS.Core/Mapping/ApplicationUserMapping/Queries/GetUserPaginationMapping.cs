using SRMS.Core.Features.ApplicationUser.Queries.Results;
using SRMS.Data.DTOs;
using SRMS.Data.Entities.Identity;

namespace SRMS.Core.Mapping.ApplicationUserMapping
{
    public partial class ApplicationUserProfile
    {
        public void GetUserPaginationMapping()
        {
            CreateMap<User, UserDTOs>();

        }
    }
}