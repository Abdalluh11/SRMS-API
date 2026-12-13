using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Resources;
using SRMS.Data.DTOs;
using SRMS.Service.Abstracts;
using SRMS.Service.Models;

namespace SRMS.Core.Features.KitchenDepartmentManagement;

public sealed class KitchenDepartmentManagementHandler : ResponseHandler,
    IRequestHandler<GetKitchenDepartmentsQuery, Response<KitchenDepartmentManagementDto>>,
    IRequestHandler<GetKitchenDepartmentOptionsQuery, Response<KitchenDepartmentManagementOptionsDto>>,
    IRequestHandler<CreateKitchenDepartmentCommand, Response<string>>,
    IRequestHandler<UpdateKitchenDepartmentCommand, Response<string>>,
    IRequestHandler<DeleteKitchenDepartmentCommand, Response<string>>
{
    private readonly IKitchenDepartmentManagementService _service;

    public KitchenDepartmentManagementHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IKitchenDepartmentManagementService service) : base(stringLocalizer)
    {
        _service = service;
    }

    public async Task<Response<KitchenDepartmentManagementDto>> Handle(GetKitchenDepartmentsQuery request, CancellationToken cancellationToken)
        => Success(await _service.GetAllAsync(cancellationToken));

    public async Task<Response<KitchenDepartmentManagementOptionsDto>> Handle(GetKitchenDepartmentOptionsQuery request, CancellationToken cancellationToken)
        => Success(new List<KitchenDepartmentManagementOptionsDto> { await _service.GetOptionsAsync(cancellationToken) });

    public async Task<Response<string>> Handle(CreateKitchenDepartmentCommand request, CancellationToken cancellationToken)
    {
        var result = await _service.CreateAsync(new KitchenDepartmentCreateDto
        {
            Name = request.Name,
            UserName = request.UserName,
            Email = request.Email,
            Password = request.Password,
            ConfirmPassword = request.ConfirmPassword,
            KitchenId = request.KitchenId
        }, cancellationToken);
        return ToResponse(result, created: true);
    }

    public async Task<Response<string>> Handle(UpdateKitchenDepartmentCommand request, CancellationToken cancellationToken)
    {
        var result = await _service.UpdateAsync(new KitchenDepartmentUpdateDto
        {
            Id = request.Id,
            Name = request.Name,
            UserName = request.UserName,
            Email = request.Email,
            KitchenId = request.KitchenId,
            IsActive = request.IsActive
        }, cancellationToken);
        return ToResponse(result, created: false);
    }

    public async Task<Response<string>> Handle(DeleteKitchenDepartmentCommand request, CancellationToken cancellationToken)
        => ToResponse(await _service.DeleteAsync(request.Id, cancellationToken), created: false);

    private Response<string> ToResponse(KitchenOperationResult result, bool created)
    {
        if (!result.Succeeded)
        {
            return result.Code switch
            {
                "NotFound" => NotFound<string>(result.Message),
                _ => BadRequest<string>(result.Message)
            };
        }

        var response = created ? Created(new List<string>()) : Updated<string>();
        response.Message = result.Message;
        return response;
    }
}
