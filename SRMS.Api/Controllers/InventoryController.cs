using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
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
}
