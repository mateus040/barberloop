using Cadeira.App.Security;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.ViewModels.Schedule;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cadeira.App.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/panel")]
public sealed class ScheduleController(IScheduleService schedule) : ControllerBase
{
    [HttpPut("schedule")]
    public async Task<IActionResult> SetSchedule(SetScheduleViewModel input, CancellationToken ct)
    {
        await schedule.SetScheduleAsync(User.GetStaff(), input, ct);
        return NoContent();
    }

    [HttpPost("blocks")]
    public async Task<ActionResult<BlockViewModel>> AddBlock(CreateBlockViewModel input, CancellationToken ct) =>
        Ok(await schedule.AddBlockAsync(User.GetStaff(), input, ct));

    [HttpDelete("blocks/{id:guid}")]
    public async Task<IActionResult> RemoveBlock(Guid id, CancellationToken ct)
    {
        await schedule.RemoveBlockAsync(User.GetStaff(), id, ct);
        return NoContent();
    }
}
