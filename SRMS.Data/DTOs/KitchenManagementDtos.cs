namespace SRMS.Data.DTOs;

public sealed class KitchenManagementDto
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

public sealed class KitchenManagerOptionDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public bool IsActive { get; init; }
}

public sealed class KitchenManagementOptionsDto
{
    public int? KitchenRoleId { get; init; }
    public IReadOnlyList<KitchenManagerOptionDto> Managers { get; init; } = [];
}

public sealed class KitchenCreateDto
{
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string ConfirmPassword { get; init; } = string.Empty;
    public int ManagerId { get; init; }
    public string? Description { get; init; }
}

public sealed class KitchenUpdateDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public int ManagerId { get; init; }
    public string? Description { get; init; }
    public bool IsActive { get; init; }
}
