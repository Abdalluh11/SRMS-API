using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.RoleApp.Quaries.Results;

namespace SRMS.Core.Features.RoleApp.Quaries.Models
{
    public class GetRolesListQuery : IRequest<Response<GetRolesListResult>>
    {
    }
}
