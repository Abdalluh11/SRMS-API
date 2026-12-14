using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SRMS.Service.Abstracts;

namespace SRMS.Api.Controllers;

[ApiController]
[Authorize]
public sealed class PosManagementController : ControllerBase
{
    private readonly IPosManagementService _service;

    public PosManagementController(IPosManagementService service) => _service = service;

    [HttpGet("/PosManagement")]
    public async Task<IActionResult> Get(CancellationToken cancellationToken) =>
        Ok(await _service.GetDataAsync(cancellationToken));

    [HttpPost("/PosManagement/Pos")]
    public Task<IActionResult> CreatePos([FromBody] PosSaleCreateInput input, CancellationToken ct) => Execute(async () =>
        StatusCode(StatusCodes.Status201Created, await _service.CreatePosAsync(input, ct)));

    [HttpPut("/PosManagement/Pos/{id:int}")]
    public Task<IActionResult> UpdatePos(int id, [FromBody] PosSaleInput input, CancellationToken ct) => Execute(async () =>
        await _service.UpdatePosAsync(id, input, ct) is { } item ? Ok(item) : NotFound());

    [HttpDelete("/PosManagement/Pos/{id:int}")]
    public Task<IActionResult> DeletePos(int id, CancellationToken ct) => Execute(async () =>
        await _service.DeletePosAsync(id, ct) ? NoContent() : NotFound());

    [HttpPost("/PosManagement/Assignments")]
    public Task<IActionResult> CreateAssignment([FromBody] PosCashierInput input, CancellationToken ct) => Execute(async () =>
        StatusCode(StatusCodes.Status201Created, await _service.CreateAssignmentAsync(input, ct)));

    [HttpPut("/PosManagement/Assignments/{id:int}")]
    public Task<IActionResult> UpdateAssignment(int id, [FromBody] PosCashierInput input, CancellationToken ct) => Execute(async () =>
        await _service.UpdateAssignmentAsync(id, input, ct) is { } item ? Ok(item) : NotFound());

    [HttpDelete("/PosManagement/Assignments/{id:int}")]
    public Task<IActionResult> DeleteAssignment(int id, CancellationToken ct) => Execute(async () =>
        await _service.DeleteAssignmentAsync(id, ct) ? NoContent() : NotFound());

    [HttpPost("/PosManagement/Payments")]
    public Task<IActionResult> CreatePayment([FromBody] OrderPaymentInput input, CancellationToken ct) => Execute(async () =>
        StatusCode(StatusCodes.Status201Created, await _service.CreatePaymentAsync(input, ct)));

    [HttpPut("/PosManagement/Payments/{id:int}")]
    public Task<IActionResult> UpdatePayment(int id, [FromBody] OrderPaymentInput input, CancellationToken ct) => Execute(async () =>
        await _service.UpdatePaymentAsync(id, input, ct) is { } item ? Ok(item) : NotFound());

    [HttpDelete("/PosManagement/Payments/{id:int}")]
    public Task<IActionResult> DeletePayment(int id, CancellationToken ct) => Execute(async () =>
        await _service.DeletePaymentAsync(id, ct) ? NoContent() : NotFound());

    private static async Task<IActionResult> Execute(Func<Task<IActionResult>> action)
    {
        try { return await action(); }
        catch (ArgumentException ex) { return new BadRequestObjectResult(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return new ConflictObjectResult(new { message = ex.Message }); }
    }
}
