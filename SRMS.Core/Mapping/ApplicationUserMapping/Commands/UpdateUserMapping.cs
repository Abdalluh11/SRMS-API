using SRMS.Core.Features.ApplicationUser.Commands.Models;
using SRMS.Data.Entities.Identity;

namespace SRMS.Core.Mapping.ApplicationUserMapping
{
    public partial class ApplicationUserProfile
    {
        public void UpdateUserMapping()
        {
            CreateMap<EditUserCommand, User>();
        }
    }
}
