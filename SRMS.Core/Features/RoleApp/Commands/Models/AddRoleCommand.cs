using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.RoleApp.Quaries.Results;

namespace SRMS.Core.Features.RoleApp.Commands.Models
{
    public class AddRoleCommand : IRequest<Response<GetRoleByIdResult>>
    {
        public string RoleName { get; set; } = null!;
    }
}
