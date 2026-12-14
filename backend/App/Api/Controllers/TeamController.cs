using Cadeira.App.Security;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.ViewModels.Team;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cadeira.App.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/panel")]
public sealed class TeamController(ITeamService team) : ControllerBase
{
    [HttpPost("barbers")]
    public async Task<ActionResult<BarberViewModel>> AddBarber(CreateBarberViewModel input, CancellationToken ct) =>
        Ok(await team.AddBarberAsync(User.GetStaff(), input, ct));

    [HttpPut("barbers/{id:guid}")]
    public async Task<ActionResult<BarberViewModel>> UpdateBarber(
        Guid id, UpdateBarberViewModel input, CancellationToken ct) =>
        Ok(await team.UpdateBarberAsync(User.GetStaff(), id, input, ct));

    [HttpPost("members")]
    public async Task<ActionResult<MemberViewModel>> AddMember(CreateMemberViewModel input, CancellationToken ct) =>
        Ok(await team.AddMemberAsync(User.GetStaff(), input, ct));

    [HttpDelete("members/{id:guid}")]
    public async Task<IActionResult> RemoveMember(Guid id, CancellationToken ct)
    {
        await team.RemoveMemberAsync(User.GetStaff(), id, ct);
        return NoContent();
    }
}
