using MediatR;
using SRMS.Core.Bases;

namespace SRMS.Core.Features.KitchenCore.Commands.Models;

public sealed class CreateKitchenCommand : IRequest<Response<string>>
{
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string ConfirmPassword { get; init; } = string.Empty;
    public int ManagerId { get; init; }
    public string? Description { get; init; }
}
