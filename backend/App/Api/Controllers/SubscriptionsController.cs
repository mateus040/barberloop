using Cadeira.App.Configurations;
using Cadeira.App.Security;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.ViewModels.Subscriptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cadeira.App.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/panel/subscription")]
public sealed class SubscriptionsController(ISubscriptionService subscription) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PlanViewModel>> Get(CancellationToken ct) =>
        Ok(await subscription.GetAsync(User.GetStaff(), ct));

    [HttpPost("cancel")]
    public async Task<ActionResult<PlanCancellationViewModel>> Cancel(CancellationToken ct) =>
        Ok(await subscription.CancelAsync(User.GetStaff(), ct));

    [DevelopmentOnly]
    [HttpPost("simulate")]
    public async Task<ActionResult<SubscriptionViewModel>> Simulate(SimulatePlanViewModel input, CancellationToken ct) =>
        Ok(await subscription.SimulateAsync(User.GetStaff(), input, ct));
}
