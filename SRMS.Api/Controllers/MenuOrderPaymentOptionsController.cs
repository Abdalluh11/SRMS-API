using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.OrderMenuCore.Queries.Models;

namespace SRMS.Api.Controllers;

[ApiController]
[Authorize]
public sealed class MenuOrderPaymentOptionsController : AppControllerBase
{
    [HttpGet("/MenuOrder/PaymentOptions")]
    public async Task<IActionResult> GetPaymentOptions([FromQuery] string source = "cashier")
    {
        int? currentUserId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)
            ? userId
            : null;

        var result = await Mediator.Send(new GetMenuOrderPaymentOptionsQuery
        {
            Source = source,
            CurrentUserId = currentUserId
        });

        return NewResult(result);
    }

}
