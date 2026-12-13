using MediatR;
using SRMS.Core.Bases;
using SRMS.Data.DTOs;

namespace SRMS.Core.Features.KitchenDepartmentManagement;

public sealed class GetKitchenDepartmentsQuery : IRequest<Response<KitchenDepartmentManagementDto>>;
public sealed class GetKitchenDepartmentOptionsQuery : IRequest<Response<KitchenDepartmentManagementOptionsDto>>;

public sealed class CreateKitchenDepartmentCommand : IRequest<Response<string>>
{
    public string Name { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string ConfirmPassword { get; init; } = string.Empty;
    public int KitchenId { get; init; }
}

public sealed class UpdateKitchenDepartmentCommand : IRequest<Response<string>>
{
    public int Id { get; set; }
    public string Name { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public int KitchenId { get; init; }
    public bool IsActive { get; init; }
}

public sealed class DeleteKitchenDepartmentCommand : IRequest<Response<string>>
{
    public int Id { get; init; }
}
