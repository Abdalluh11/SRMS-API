namespace SRMS.Core.Features.PaymentMethodCore.Queries.Results;

public sealed class PaymentMethodResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
}
