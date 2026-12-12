using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.EmployeeCore.Commands.Models;
using SRMS.Core.Features.EmployeeCore.Queries.Models;

namespace SRMS.Api.Controllers;

[ApiController]
public sealed class EmployeeController : AppControllerBase
{
    [HttpGet("/Employee")]
    public async Task<IActionResult> GetAllEmployee(CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetAllEmployeeQuery(), cancellationToken);
        return NewResult(result);
    }

    [HttpGet("/Employee/{id:int}")]
    public async Task<IActionResult> GetEmployeeById(int id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new GetEmployeeByIdQuery(id), cancellationToken);
        return NewResult(result);
    }

    [HttpPost("/Employee")]
    public async Task<IActionResult> CreateEmployee(
        [FromBody] CreateEmployeeCommand command,
        CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(command, cancellationToken);
        return NewResult(result);
    }

    [HttpPut("/Employee/{id:int}")]
    public async Task<IActionResult> UpdateEmployee(
        int id,
        [FromBody] UpdateEmployeeCommand command,
        CancellationToken cancellationToken)
    {
        command.Id = id;
        var result = await Mediator.Send(command, cancellationToken);
        return NewResult(result);
    }

    [HttpDelete("/Employee/{id:int}")]
    public async Task<IActionResult> DeleteEmployee(int id, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new DeleteEmployeeCommand(id), cancellationToken);
        return NewResult(result);
    }
}
