using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.KitchenDepartmentManagement;

namespace SRMS.Api.Controllers;

[ApiController]
[Route("KitchenDepartment/management")]
public sealed class KitchenDepartmentManagementController : AppControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        => NewResult(await Mediator.Send(new GetKitchenDepartmentsQuery(), cancellationToken));

    [HttpGet("options")]
    public async Task<IActionResult> GetOptions(CancellationToken cancellationToken)
        => NewResult(await Mediator.Send(new GetKitchenDepartmentOptionsQuery(), cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Create(CreateKitchenDepartmentCommand command, CancellationToken cancellationToken)
        => NewResult(await Mediator.Send(command, cancellationToken));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateKitchenDepartmentCommand command, CancellationToken cancellationToken)
    {
        command.Id = id;
        return NewResult(await Mediator.Send(command, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        => NewResult(await Mediator.Send(new DeleteKitchenDepartmentCommand { Id = id }, cancellationToken));
}
