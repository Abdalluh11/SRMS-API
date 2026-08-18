
using MediatR;
using SRMS.Core.Bases;
using SRMS.Data.Results;

namespace SRMS.Core.Features.Authentication.Commands.Models
{
    public class SignInCommand : IRequest<Response<JwtAuthResult>>
    {
        public string username { get; set; } = null!;
        //public string email { get; set; }
        public string password { get; set; } = null!;
    }
}
