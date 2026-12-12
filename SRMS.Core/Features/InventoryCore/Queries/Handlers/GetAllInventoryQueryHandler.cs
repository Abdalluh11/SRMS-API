using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.InventoryCore.Queries.Models;
using SRMS.Core.Features.InventoryCore.Queries.Responses;
using SRMS.Core.Resources;
using SRMS.Infrustructure.Abstracts;

namespace SRMS.Core.Features.InventoryCore.Queries.Handlers;

public sealed class GetAllInventoryQueryHandler
    : ResponseHandler, IRequestHandler<GetAllInventoryQuery, Response<GetInventoryResponse>>
{
    private readonly IInventoryRepository _inventoryRepository;

    public GetAllInventoryQueryHandler(
        IInventoryRepository inventoryRepository,
        IStringLocalizer<SharedResources> stringLocalizer)
        : base(stringLocalizer)
    {
        _inventoryRepository = inventoryRepository;
    }

    public async Task<Response<GetInventoryResponse>> Handle(
        GetAllInventoryQuery request,
        CancellationToken cancellationToken)
    {
        var inventories = await _inventoryRepository.GetEntityListAsync();
        var result = inventories
            .OrderBy(inventory => inventory.Id)
            .Select(inventory => new GetInventoryResponse
            {
                Id = inventory.Id,
                Name = inventory.Name,
                Location = inventory.Location,
                Type = inventory.Type,
                AccountId = inventory.AccountId,
            })
            .ToList();

        return Success<GetInventoryResponse>(result);
    }
}
