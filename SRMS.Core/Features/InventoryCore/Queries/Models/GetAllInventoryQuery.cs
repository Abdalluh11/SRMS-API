using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.InventoryCore.Queries.Responses;

namespace SRMS.Core.Features.InventoryCore.Queries.Models;

public sealed class GetAllInventoryQuery : IRequest<Response<GetInventoryResponse>>
{
}
