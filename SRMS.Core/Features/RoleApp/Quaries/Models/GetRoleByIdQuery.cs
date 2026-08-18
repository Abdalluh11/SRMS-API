using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.RoleApp.Quaries.Results;

namespace SRMS.Core.Features.RoleApp.Quaries.Models
{
    public class GetRoleByIdQuery : IRequest<Response<GetRoleByIdResult>>
    {
        public int Id { get; set; }
        public GetRoleByIdQuery(int id) 
        {
            Id = id;
        }

    }
}
