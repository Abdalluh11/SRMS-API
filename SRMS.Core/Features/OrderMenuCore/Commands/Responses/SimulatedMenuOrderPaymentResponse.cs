namespace SRMS.Core.Features.OrderMenuCore.Commands.Responses;

public sealed class SimulatedMenuOrderPaymentResponse
{
    public int OrderId { get; init; }
    public decimal TotalAmount { get; init; }
    public decimal PaidAmount { get; init; }
    public decimal DueAmount { get; init; }
    public string PaymentStatus { get; init; } = string.Empty;
    public bool IsPaymentSimulated { get; init; }
    public string? SimulationReference { get; init; }
}
