using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.InventoryCore.Commands.Models;
using SRMS.Core.Features.InventoryCore.Queries.Models;

namespace SRMS.Api.Controllers;

[ApiController]
public sealed class InventoryController : AppControllerBase
{
    [HttpGet("/Inventory")]
    public async Task<IActionResult> GetAllInventory()
    {
        var result = await Mediator.Send(new GetAllInventoryQuery());
        return NewResult(result);
    }

    [HttpPost("/Inventory")]
    public async Task<IActionResult> CreateInventory([FromBody] CreateInventoryCommand command)
    {
        var result = await Mediator.Send(command);
        return NewResult(result);
    }

    [HttpPut("/Inventory/{id:int}")]
    public async Task<IActionResult> UpdateInventory(int id, [FromBody] UpdateInventoryCommand command)
    {
        command.Id = id;
        var result = await Mediator.Send(command);
        return NewResult(result);
    }

    [HttpDelete("/Inventory/{id:int}")]
    public async Task<IActionResult> DeleteInventory(int id)
    {
        var result = await Mediator.Send(new DeleteInventoryCommand { Id = id });
        return NewResult(result);
    }
}
