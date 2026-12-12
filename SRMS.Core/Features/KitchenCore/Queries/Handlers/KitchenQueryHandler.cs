using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.KitchenCore.Queries.Models;
using SRMS.Core.Features.KitchenCore.Queries.Responses;
using SRMS.Core.Resources;
using SRMS.Service.Abstracts;

namespace SRMS.Core.Features.KitchenCore.Queries.Handlers;

public sealed class KitchenQueryHandler : ResponseHandler,
    IRequestHandler<GetAllKitchenQuery, Response<GetAllKitchenResponse>>,
    IRequestHandler<GetKitchenManagementOptionsQuery, Response<KitchenManagementOptionsResponse>>
{
    private readonly IKitchenService _kitchenService;

    public KitchenQueryHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IKitchenService kitchenService) : base(stringLocalizer)
    {
        _kitchenService = kitchenService;
    }

    public async Task<Response<GetAllKitchenResponse>> Handle(
        GetAllKitchenQuery request,
        CancellationToken cancellationToken)
    {
        var kitchens = await _kitchenService.GetAllForManagementAsync(cancellationToken);
        var response = kitchens.Select(kitchen => new GetAllKitchenResponse
        {
            Id = kitchen.Id,
            Name = kitchen.Name,
            Email = kitchen.Email,
            Description = kitchen.Description,
            ManagerId = kitchen.ManagerId,
            ManagerName = kitchen.ManagerName,
            SubInventoryId = kitchen.SubInventoryId,
            SubInventoryName = kitchen.SubInventoryName,
            IsActive = kitchen.IsActive
        }).ToList();

        return Success(response);
    }

    public async Task<Response<KitchenManagementOptionsResponse>> Handle(
        GetKitchenManagementOptionsQuery request,
        CancellationToken cancellationToken)
    {
        var options = await _kitchenService.GetManagementOptionsAsync(cancellationToken);
        var response = new KitchenManagementOptionsResponse
        {
            KitchenRoleId = options.KitchenRoleId,
            Managers = options.Managers.Select(manager => new KitchenManagerOptionResponse
            {
                Id = manager.Id,
                Name = manager.Name,
                IsActive = manager.IsActive
            }).ToList()
        };

        return Success(new List<KitchenManagementOptionsResponse> { response });
    }
}
