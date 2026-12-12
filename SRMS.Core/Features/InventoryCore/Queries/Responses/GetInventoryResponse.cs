namespace SRMS.Core.Features.InventoryCore.Queries.Responses;

public sealed class GetInventoryResponse
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Location { get; set; }
    public string Type { get; set; } = string.Empty;
    public int AccountId { get; set; }
}
