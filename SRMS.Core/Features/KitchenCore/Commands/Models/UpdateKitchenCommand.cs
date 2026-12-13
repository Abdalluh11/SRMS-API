using MediatR;
using SRMS.Core.Bases;

namespace SRMS.Core.Features.KitchenCore.Commands.Models;

public sealed class UpdateKitchenCommand : IRequest<Response<string>>
{
    public int Id { get; set; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public int ManagerId { get; init; }
    public string? Description { get; init; }
    public bool IsActive { get; init; }
}
