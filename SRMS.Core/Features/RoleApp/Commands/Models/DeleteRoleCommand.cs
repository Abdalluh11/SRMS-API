using MediatR;
using SRMS.Core.Bases;

namespace SRMS.Core.Features.RoleApp.Commands.Models
{
    public class DeleteRoleCommand : IRequest<Response<string>>
    {
        public int Id { get; set; }
        public DeleteRoleCommand(int id)
        {
            Id = id;
        }
    }
}
