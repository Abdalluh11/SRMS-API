using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.KitchenCore.Commands.Models;
using SRMS.Core.Features.KitchenCore.Queries.Models;

namespace SRMS.Api.Controllers;

[ApiController]
public sealed class KitchenController : AppControllerBase
{
    [HttpGet("/Kitchen")]
    public async Task<IActionResult> GetAllKitchen(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetAllKitchenQuery(), cancellationToken);
        return NewResult(result);
    }

    [HttpGet("/Kitchen/Options")]
    public async Task<IActionResult> GetKitchenOptions(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetKitchenManagementOptionsQuery(), cancellationToken);
        return NewResult(result);
    }

    [HttpPost("/Kitchen")]
    public async Task<IActionResult> CreateKitchen(
        [FromBody] CreateKitchenCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return NewResult(result);
    }

    [HttpPut("/Kitchen/{id:int}")]
    public async Task<IActionResult> UpdateKitchen(
        int id,
        [FromBody] UpdateKitchenCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;
        var result = await Mediator.Send(command, cancellationToken);
        return NewResult(result);
    }

    [HttpDelete("/Kitchen/{id:int}")]
    public async Task<IActionResult> DeleteKitchen(int id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new DeleteKitchenCommand { Id = id }, cancellationToken);
        return NewResult(result);
    }
}
