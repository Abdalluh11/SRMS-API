using MediatR;
using SRMS.Core.Bases;
using SRMS.Data.Requests;

namespace SRMS.Core.Features.RoleApp.Commands.Models
{
    public class EditRoleCommand : EditRoleRequest, IRequest<Response<string>>
    {

    }
}
