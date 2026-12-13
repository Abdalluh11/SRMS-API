using MediatR;
using SRMS.Core.Bases;

namespace SRMS.Core.Features.KitchenCore.Commands.Models;

public sealed class DeleteKitchenCommand : IRequest<Response<string>>
{
    public int Id { get; init; }
}
