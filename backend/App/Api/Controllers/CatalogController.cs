using Cadeira.App.Security;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.ViewModels.Catalog;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cadeira.App.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/panel")]
public sealed class CatalogController(ICatalogService catalog) : ControllerBase
{
    [HttpGet("catalog")]
    public async Task<ActionResult<PanelCatalogViewModel>> GetCatalog(CancellationToken ct) =>
        Ok(await catalog.GetCatalogAsync(User.GetStaff(), ct));

    [HttpPost("services")]
    public async Task<ActionResult<ServiceViewModel>> AddService(SaveServiceViewModel input, CancellationToken ct) =>
        Ok(await catalog.AddServiceAsync(User.GetStaff(), input, ct));

    [HttpPut("services/{id:guid}")]
    public async Task<ActionResult<ServiceViewModel>> UpdateService(
        Guid id, SaveServiceViewModel input, CancellationToken ct) =>
        Ok(await catalog.UpdateServiceAsync(User.GetStaff(), id, input, ct));

    [HttpPut("barbers/{id:guid}/services")]
    public async Task<IActionResult> Qualify(Guid id, [FromBody] Guid[] services, CancellationToken ct)
    {
        await catalog.QualifyAsync(User.GetStaff(), id, services, ct);
        return NoContent();
    }
}
