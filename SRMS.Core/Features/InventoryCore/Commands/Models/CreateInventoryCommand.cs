using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.InventoryCore.Queries.Responses;

namespace SRMS.Core.Features.InventoryCore.Commands.Models;

public sealed class CreateInventoryCommand : IRequest<Response<GetInventoryResponse>>
{
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string Type { get; set; } = string.Empty;
}
