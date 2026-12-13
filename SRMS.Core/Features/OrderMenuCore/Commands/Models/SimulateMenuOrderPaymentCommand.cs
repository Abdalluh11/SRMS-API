using System.Text.Json.Serialization;
using MediatR;
using SRMS.Core.Bases;
using SRMS.Core.Features.OrderMenuCore.Commands.Responses;

namespace SRMS.Core.Features.OrderMenuCore.Commands.Models;

public sealed class SimulateMenuOrderPaymentCommand : IRequest<Response<SimulatedMenuOrderPaymentResponse>>
{
    public string Source { get; init; } = "cashier";
    public List<SimulatedMenuOrderItemRequest> Items { get; init; } = [];
    public List<SimulatedMenuOrderPaymentRequest> Payments { get; init; } = [];

    [JsonIgnore]
    public int? CurrentUserId { get; set; }
}

public sealed class SimulatedMenuOrderItemRequest
{
    public int ProductId { get; init; }
    public int ProductSizeId { get; init; }
    public int Quantity { get; init; }
}

public sealed class SimulatedMenuOrderPaymentRequest
{
    public string OptionId { get; init; } = string.Empty;
    public decimal Amount { get; init; }
}
