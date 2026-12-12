using MediatR;
using SRMS.Core.Bases;

namespace SRMS.Core.Features.InventoryCore.Commands.Models;

public sealed class DeleteInventoryCommand : IRequest<Response<string>>
{
    public int Id { get; set; }
}
