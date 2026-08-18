using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.ApplicationUser.Queries.Results;

namespace SRMS.Core.Features.ApplicationUser.Queries.Models
{
    public class GetUserByIdQuery : IRequest<Response<GetUserByIdResponse>>
    {
        public int Id { get; set; }
        public GetUserByIdQuery(int id)
        {
            Id = id;
        }
    }
}
