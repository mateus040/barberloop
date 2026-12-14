using Cadeira.App.Configurations;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.ViewModels.Schedule;
using Cadeira.Business.ViewModels.Shops;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.RateLimiting;

namespace Cadeira.App.Api.Controllers;

[ApiController]
[Route("api/public/shops/{slug}")]
[EnableRateLimiting(ApiConfig.PublicRateLimit)]
public sealed class PublicShopsController(IPublicShopService shops) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PublicShopViewModel>> Get(string slug, CancellationToken ct) =>
        Ok(await shops.GetAsync(slug, ct));

    [HttpGet("availability")]
    public async Task<ActionResult<IReadOnlyList<SlotViewModel>>> Availability(
        string slug, [BindRequired] Guid serviceId, [BindRequired] DateOnly date, Guid? barberId, CancellationToken ct) =>
        Ok(await shops.CheckAvailabilityAsync(slug, serviceId, date, barberId, ct));
}
