namespace SRMS.Data.DTOs;

public sealed class KitchenDepartmentProductDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string ImageUrl { get; init; } = string.Empty;
}

public sealed class KitchenDepartmentManagementDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public int KitchenId { get; init; }
    public string? KitchenName { get; init; }
    public int SubInventoryId { get; init; }
    public string? SubInventoryName { get; init; }
    public bool IsActive { get; init; }
    public IReadOnlyList<KitchenDepartmentProductDto> Products { get; init; } = [];
}

public sealed class KitchenDepartmentKitchenOptionDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public bool IsActive { get; init; }
}

public sealed class KitchenDepartmentManagementOptionsDto
{
    public int? KitchenDepartmentRoleId { get; init; }
    public IReadOnlyList<KitchenDepartmentKitchenOptionDto> Kitchens { get; init; } = [];
}

public sealed class KitchenDepartmentCreateDto
{
    public string Name { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string ConfirmPassword { get; init; } = string.Empty;
    public int KitchenId { get; init; }
}

public sealed class KitchenDepartmentUpdateDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public int KitchenId { get; init; }
    public bool IsActive { get; init; }
}
