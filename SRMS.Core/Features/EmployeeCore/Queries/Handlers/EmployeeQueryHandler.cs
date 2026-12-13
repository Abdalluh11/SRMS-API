using AutoMapper;
using MediatR;
using Microsoft.Extensions.Localization;
using SRMS.Core.Bases;
using SRMS.Core.Features.EmployeeCore.Queries.Models;
using SRMS.Core.Features.EmployeeCore.Queries.Responses;
using SRMS.Core.Resources;
using SRMS.Service.Abstracts;

namespace SRMS.Core.Features.EmployeeCore.Queries.Handlers;

public sealed class EmployeeQueryHandler : ResponseHandler,
    IRequestHandler<GetAllEmployeeQuery, Response<GetAllEmployeeResponse>>,
    IRequestHandler<GetEmployeeByIdQuery, Response<GetAllEmployeeResponse>>
{
    private readonly ISystemServiceManager _systemServiceManager;
    private readonly IMapper _mapper;
    private readonly IStringLocalizer<SharedResources> _localizer;

    public EmployeeQueryHandler(
        IStringLocalizer<SharedResources> localizer,
        ISystemServiceManager systemServiceManager,
        IMapper mapper) : base(localizer)
    {
        _mapper = mapper;
        _systemServiceManager = systemServiceManager;
        _localizer = localizer;
    }

    public async Task<Response<GetAllEmployeeResponse>> Handle(
        GetAllEmployeeQuery request,
        CancellationToken cancellationToken)
    {
        var employees = await _systemServiceManager.userPartyDetailsService.GetEmployeesAsync();
        var response = _mapper.Map<List<GetAllEmployeeResponse>>(employees);
        return Success<GetAllEmployeeResponse>(response);
    }

    public async Task<Response<GetAllEmployeeResponse>> Handle(
        GetEmployeeByIdQuery request,
        CancellationToken cancellationToken)
    {
        var employees = await _systemServiceManager.userPartyDetailsService.GetEmployeesAsync();
        var employee = employees.FirstOrDefault(item => item.EmployeeId == request.Id);
        if (employee is null)
            return NotFound<GetAllEmployeeResponse>(_localizer[SharedResourcesKeys.NotFound]);

        return Success<GetAllEmployeeResponse>(new List<GetAllEmployeeResponse>
        {
            _mapper.Map<GetAllEmployeeResponse>(employee)
        });
    }
}
