using Cadeira.App.Security;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cadeira.App.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/panel")]
public sealed class CatalogController(ICatalogService catalog) : ControllerBase
{
    [HttpGet("shop")]
    public async Task<IActionResult> GetShop(CancellationToken ct) => Ok(await catalog.GetShopAsync(User.GetStaff(), ct));

    [HttpPut("shop")]
    public async Task<IActionResult> UpdateShop(ShopEdit input, CancellationToken ct) => Ok(await catalog.UpdateShopAsync(User.GetStaff(), input, ct));

    [HttpGet("catalog")]
    public async Task<IActionResult> GetCatalog(CancellationToken ct) => Ok(await catalog.GetCatalogAsync(User.GetStaff(), ct));

    [HttpPost("barbers")]
    public async Task<IActionResult> AddBarber(BarberInput input, CancellationToken ct) => Ok(await catalog.AddBarberAsync(User.GetStaff(), input, ct));

    [HttpPut("barbers/{id:guid}")]
    public async Task<IActionResult> UpdateBarber(Guid id, BarberEdit input, CancellationToken ct) => Ok(await catalog.UpdateBarberAsync(User.GetStaff(), id, input, ct));

    [HttpPost("members")]
    public async Task<IActionResult> AddMember(MemberInput input, CancellationToken ct) => Ok(await catalog.AddMemberAsync(User.GetStaff(), input, ct));

    [HttpDelete("members/{id:guid}")]
    public async Task<IActionResult> RemoveMember(Guid id, CancellationToken ct)
    {
        await catalog.RemoveMemberAsync(User.GetStaff(), id, ct);
        return NoContent();
    }

    [HttpPost("services")]
    public async Task<IActionResult> AddService(ServiceInput input, CancellationToken ct) => Ok(await catalog.AddServiceAsync(User.GetStaff(), input, ct));

    [HttpPut("services/{id:guid}")]
    public async Task<IActionResult> UpdateService(Guid id, ServiceInput input, CancellationToken ct) => Ok(await catalog.UpdateServiceAsync(User.GetStaff(), id, input, ct));

    [HttpPut("barbers/{id:guid}/services")]
    public async Task<IActionResult> Qualify(Guid id, [FromBody] Guid[] services, CancellationToken ct)
    {
        await catalog.QualifyAsync(User.GetStaff(), id, services, ct);
        return NoContent();
    }

    [HttpPut("schedule")]
    public async Task<IActionResult> SetSchedule(ShiftInput input, CancellationToken ct)
    {
        await catalog.SetScheduleAsync(User.GetStaff(), input, ct);
        return NoContent();
    }

    [HttpPost("blocks")]
    public async Task<IActionResult> AddBlock(BlockInput input, CancellationToken ct) => Ok(await catalog.AddBlockAsync(User.GetStaff(), input, ct));

    [HttpDelete("blocks/{id:guid}")]
    public async Task<IActionResult> RemoveBlock(Guid id, CancellationToken ct)
    {
        await catalog.RemoveBlockAsync(User.GetStaff(), id, ct);
        return NoContent();
    }
}
