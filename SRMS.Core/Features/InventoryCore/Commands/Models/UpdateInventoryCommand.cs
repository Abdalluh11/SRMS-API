using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.InventoryCore.Queries.Responses;

namespace SRMS.Core.Features.InventoryCore.Commands.Models;

public sealed class UpdateInventoryCommand : IRequest<Response<GetInventoryResponse>>
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
}
