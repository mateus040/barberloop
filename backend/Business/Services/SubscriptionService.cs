using Cadeira.Business.Exceptions;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.Resources;
using Cadeira.Business.Rules;
using Cadeira.Business.Security;
using Cadeira.Business.Validations;
using Cadeira.Business.ViewModels.Subscriptions;
using Cadeira.Data.Interfaces;
using Cadeira.Domain;
using FluentValidation;

namespace Cadeira.Business.Services;

public sealed class SubscriptionService(
    StaffAccess access,
    IShopRepository shops,
    ICatalogRepository catalog,
    IValidator<SimulatePlanViewModel> validator) : ISubscriptionService
{
    public async Task<PlanViewModel> GetAsync(StaffIdentity staff, CancellationToken ct)
    {
        var member = await access.GetAsync(staff, ct);
        StaffAccess.RequireOwner(member);
        var shop = await shops.GetAsync(member.ShopId, ct);
        var sub = await shops.FindSubscriptionAsync(member.ShopId, ct);

        return new(shop.TrialEndsUtc, sub is null ? null : SubscriptionViewModel.From(sub),
            AgendaRules.CanBook(shop, sub, DateTime.UtcNow), AgendaRules.BarberLimit(sub));
    }

    public Task<PlanCancellationViewModel> CancelAsync(StaffIdentity staff, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            StaffAccess.RequireOwner(member);
            var sub = await shops.FindSubscriptionAsync(member.ShopId, ct) ?? throw RuleException.NotFound();
            sub.StopAtPeriodEnd = true;
            return new PlanCancellationViewModel(DateTime.SpecifyKind(sub.PaidThroughUtc, DateTimeKind.Utc));
        }, ct);

    public Task<SubscriptionViewModel> SimulateAsync(StaffIdentity staff, SimulatePlanViewModel input, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            StaffAccess.RequireOwner(member);
            validator.ValidateInput(input);

            if (input.Plan == Plan.Solo)
            {
                if (await catalog.CountActiveBarbersAsync(member.ShopId, ct) > 1)
                    throw RuleException.Conflict(ApiMessages.SoloRequiresOneBarber);
                if (await shops.HasReceptionAsync(member.ShopId, ct))
                    throw RuleException.Conflict(ApiMessages.SoloRequiresNoReception);
            }

            var sub = await shops.FindSubscriptionAsync(member.ShopId, ct);
            if (sub is null)
            {
                sub = new Subscription { ShopId = member.ShopId };
                shops.Add(sub);
            }
            sub.Plan = input.Plan;
            sub.PaidThroughUtc = DateTime.UtcNow.AddDays(30);
            sub.StopAtPeriodEnd = false;
            return SubscriptionViewModel.From(sub);
        }, ct);
}
