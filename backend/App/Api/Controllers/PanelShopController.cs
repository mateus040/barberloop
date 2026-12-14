using Cadeira.App.Security;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.ViewModels.Shops;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cadeira.App.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/panel/shop")]
public sealed class PanelShopController(IPanelShopService shops) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PanelShopViewModel>> Get(CancellationToken ct) =>
        Ok(await shops.GetAsync(User.GetStaff(), ct));

    [HttpPut]
    public async Task<ActionResult<ShopViewModel>> Update(UpdateShopViewModel input, CancellationToken ct) =>
        Ok(await shops.UpdateAsync(User.GetStaff(), input, ct));
}
