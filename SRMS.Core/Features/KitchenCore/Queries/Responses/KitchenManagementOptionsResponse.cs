namespace SRMS.Core.Features.KitchenCore.Queries.Responses;

public sealed class KitchenManagementOptionsResponse
{
    public int? KitchenRoleId { get; init; }
    public IReadOnlyList<KitchenManagerOptionResponse> Managers { get; init; } = [];
}

public sealed class KitchenManagerOptionResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public bool IsActive { get; init; }
}
