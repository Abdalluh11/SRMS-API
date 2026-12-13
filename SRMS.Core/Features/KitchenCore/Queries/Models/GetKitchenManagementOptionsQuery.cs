using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.KitchenCore.Queries.Responses;

namespace SRMS.Core.Features.KitchenCore.Queries.Models;

public sealed class GetKitchenManagementOptionsQuery : IRequest<Response<KitchenManagementOptionsResponse>>
{
}
