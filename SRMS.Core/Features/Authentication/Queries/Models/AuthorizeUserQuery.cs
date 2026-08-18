using MediatR;
using SRMS.Core.Bases;

namespace SRMS.Core.Features.Authentication.Queries.Models
{
    public class AuthorizeUserQuery : IRequest<Response<string>>
    {
        public string AccessToken { get; set; } = null!;
    }
}
