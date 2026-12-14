using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.Validations;
using Cadeira.Business.ViewModels;
using Cadeira.Data.Interfaces;
using Cadeira.Domain;

namespace Cadeira.Business.Services;

public sealed class SubscriptionService(StaffAccess access, IShopRepository shops, ICatalogRepository catalog) : ISubscriptionService
{
    public async Task<PlanView> GetAsync(StaffIdentity staff, CancellationToken ct)
    {
        var member = await access.GetAsync(staff, ct);
        Guard.Owner(member);
        var shop = await shops.GetAsync(member.ShopId, ct);
        var sub = await shops.FindSubscriptionAsync(member.ShopId, ct);
        return new(shop.TrialEndsUtc, sub, Rules.CanBook(shop, sub, DateTime.UtcNow), Rules.BarberLimit(sub));
    }

    public Task<PlanCancellation> CancelAsync(StaffIdentity staff, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            Guard.Owner(member);
            var sub = await shops.FindSubscriptionAsync(member.ShopId, ct) ?? throw Guard.Missing();
            sub.StopAtPeriodEnd = true;
            return new PlanCancellation(DateTime.SpecifyKind(sub.PaidThroughUtc, DateTimeKind.Utc));
        }, ct);

    public Task<Subscription> SimulateAsync(StaffIdentity staff, PlanInput input, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            Guard.Owner(member);
            if (!Enum.IsDefined(input.Plan)) throw new RuleException("invalid_plan", "Selecione Solo ou Team.");
            if (input.Plan == Plan.Solo)
            {
                if (await catalog.CountActiveBarbersAsync(member.ShopId, ct) > 1)
                    throw Guard.Conflict("Mantenha apenas um profissional ativo antes de simular o plano Solo.");
                if (await shops.HasReceptionAsync(member.ShopId, ct))
                    throw Guard.Conflict("Remova os acessos de recepção antes de simular o plano Solo.");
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
            return sub;
        }, ct);
}
