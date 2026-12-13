namespace SRMS.Core.Features.KitchenCore.Queries.Responses;

public sealed class GetAllKitchenResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public int ManagerId { get; init; }
    public string? ManagerName { get; init; }
    public int SubInventoryId { get; init; }
    public string? SubInventoryName { get; init; }
    public bool IsActive { get; init; }
}
