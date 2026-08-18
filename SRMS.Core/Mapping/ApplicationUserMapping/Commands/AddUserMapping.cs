using SRMS.Core.Features.ApplicationUser.Commands.Models;
using SRMS.Data.DTOs;
using SRMS.Data.Entities.Identity;

namespace SRMS.Core.Mapping.ApplicationUserMapping
{
    public partial class ApplicationUserProfile
    {
        public void AddUserMapping()
        {
            CreateMap<AddUserCommand, UserDTOs>();
        }
    }
}