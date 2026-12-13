namespace SRMS.Core.Features.OrderMenuCore.Queries.Responses;

public sealed class MenuOrderPaymentOptionResponse
{
    public string Id { get; init; } = string.Empty;
    public string Kind { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public int? BankId { get; init; }
    public int? PosId { get; init; }
    public int? PaymentMethodId { get; init; }
    public string? ImageUrl { get; init; }
    public bool IsDefault { get; init; }
}
