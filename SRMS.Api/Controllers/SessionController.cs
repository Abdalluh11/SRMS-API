using Microsoft.AspNetCore.Mvc;
using SRMS.Api.Base;
using SRMS.Core.Features.Authorization.Filters;
using SRMS.Core.Features.SessionCore.Commands.Models;
using SRMS.Core.Features.SessionCore.Queries.Models;
using SRMS.Data.Enums;

namespace SRMS.Api.Controllers
{
    [ApiController]
    public sealed class SessionController : AppControllerBase
    {
        [HttpGet("/Session")]
        [HasPermission(Permissions.SESSION_VIEW)]
        public async Task<IActionResult> GetAllSession(CancellationToken cancellationToken)
        {
            return NewResult(await Mediator.Send(new GetAllSessionQuery(), cancellationToken));
        }

        [HttpPost("/Session")]
        [HasPermission(Permissions.SESSION_CREATE)]
        public async Task<IActionResult> CreateSession(
            [FromBody] CreateSessionCommand command,
            CancellationToken cancellationToken)
        {
            return NewResult(await Mediator.Send(command, cancellationToken));
        }

        [HttpPut("/Session/{id:int}")]
        [HasPermission(Permissions.SESSION_EDIT)]
        public async Task<IActionResult> UpdateSession(
            [FromRoute] int id,
            [FromBody] UpdateSessionCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            return NewResult(await Mediator.Send(command, cancellationToken));
        }

        [HttpDelete("/Session/{id:int}")]
        [HasPermission(Permissions.SESSION_DELETE)]
        public async Task<IActionResult> DeleteSession(
            [FromRoute] int id,
            CancellationToken cancellationToken)
        {
            return NewResult(await Mediator.Send(new DeleteSessionCommand(id), cancellationToken));
        }
    }
}
