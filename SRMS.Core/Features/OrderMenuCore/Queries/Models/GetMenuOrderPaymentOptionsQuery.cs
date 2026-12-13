using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.OrderMenuCore.Queries.Responses;

namespace SRMS.Core.Features.OrderMenuCore.Queries.Models;

public sealed class GetMenuOrderPaymentOptionsQuery : IRequest<Response<MenuOrderPaymentOptionResponse>>
{
    public string Source { get; init; } = "cashier";
    public int? CurrentUserId { get; init; }
}
