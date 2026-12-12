using MediatR;
using SRMS.Core.Bases;

namespace SRMS.Core.Features.SessionCore.Commands.Models;

public sealed class CreateSessionCommand : IRequest<Response<string>>
{
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public string TableNumber { get; set; } = string.Empty;
}

public sealed class UpdateSessionCommand : IRequest<Response<string>>
{
    public int Id { get; set; }
    public string TableNumber { get; set; } = string.Empty;
    public bool Status { get; set; }
    public bool IsActive { get; set; }
}

public sealed class DeleteSessionCommand(int id) : IRequest<Response<string>>
{
    public int Id { get; } = id;
}
