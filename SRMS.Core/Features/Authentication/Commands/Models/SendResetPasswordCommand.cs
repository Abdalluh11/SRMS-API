using MediatR;
using SRMS.Core.Bases;

namespace SRMS.Core.Features.Authentication.Commands.Models
{
    public class SendResetPasswordCommand : IRequest<Response<string>>
    {
        public string Email { get; set; } = string.Empty;
    }
}
