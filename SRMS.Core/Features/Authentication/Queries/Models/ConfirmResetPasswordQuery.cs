using MediatR;
using SRMS.Core.Bases;

namespace SRMS.Core.Features.Authentication.Queries.Models
{
    public class ConfirmResetPasswordQuery : IRequest<Response<string>>
    {
        public string Code { get; set; } = null!;
        public string Email { get; set; } = null!;
    }
}
