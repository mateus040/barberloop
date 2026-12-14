using Cadeira.Domain;

namespace Cadeira.Business.ViewModels.Subscriptions;

public sealed record SubscriptionViewModel(Guid ShopId, Plan Plan, DateTime PaidThroughUtc, bool StopAtPeriodEnd)
{
    internal static SubscriptionViewModel From(Subscription subscription) =>
        new(subscription.ShopId, subscription.Plan, subscription.PaidThroughUtc, subscription.StopAtPeriodEnd);
}
