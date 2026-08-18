using SRMS.Core.Features.ApplicationUser.Queries.Results;
using SRMS.Data.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRMS.Core.Mapping.ApplicationUserMapping
{
    public partial class ApplicationUserProfile
    {
        public void GetAllUserQueryMapping()
        {
            CreateMap<UserRespone, UserViewResponse>();
        }
    }
}
