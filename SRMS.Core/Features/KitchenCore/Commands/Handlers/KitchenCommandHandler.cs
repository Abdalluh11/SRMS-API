using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.KitchenCore.Commands.Models;
using SRMS.Core.Resources;
using SRMS.Data.DTOs;
using SRMS.Service.Abstracts;
using SRMS.Service.Models;

namespace SRMS.Core.Features.KitchenCore.Commands.Handlers;

public sealed class KitchenCommandHandler : ResponseHandler,
    IRequestHandler<CreateKitchenCommand, Response<string>>,
    IRequestHandler<UpdateKitchenCommand, Response<string>>,
    IRequestHandler<DeleteKitchenCommand, Response<string>>
{
    private readonly IKitchenService _kitchenService;

    public KitchenCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IKitchenService kitchenService) : base(stringLocalizer)
    {
        _kitchenService = kitchenService;
    }

    public async Task<Response<string>> Handle(
        CreateKitchenCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _kitchenService.CreateForManagementAsync(new KitchenCreateDto
        {
            Name = request.Name,
            Email = request.Email,
            Password = request.Password,
            ConfirmPassword = request.ConfirmPassword,
            ManagerId = request.ManagerId,
            Description = request.Description
        }, cancellationToken);

        if (!result.Succeeded)
            return Failure(result);

        var response = Created(new List<string>());
        response.Message = result.Message;
        return response;
    }

    public async Task<Response<string>> Handle(
        UpdateKitchenCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _kitchenService.UpdateForManagementAsync(new KitchenUpdateDto
        {
            Id = request.Id,
            Name = request.Name,
            Email = request.Email,
            ManagerId = request.ManagerId,
            Description = request.Description,
            IsActive = request.IsActive
        }, cancellationToken);

        if (!result.Succeeded)
            return Failure(result);

        var response = Updated<string>();
        response.Message = result.Message;
        return response;
    }

    public async Task<Response<string>> Handle(
        DeleteKitchenCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _kitchenService.DeleteForManagementAsync(request.Id, cancellationToken);
        if (!result.Succeeded)
            return Failure(result);

        return Deleted<string>(result.Message);
    }

    private Response<string> Failure(KitchenOperationResult result)
    {
        return result.Code switch
        {
            "NotFound" => NotFound<string>(result.Message),
            _ => BadRequest<string>(result.Message)
        };
    }
}
