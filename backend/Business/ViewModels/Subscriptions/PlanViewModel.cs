namespace Cadeira.Business.ViewModels.Subscriptions;

public sealed record PlanViewModel(
    DateTime TrialEndsUtc,
    SubscriptionViewModel? Subscription,
    bool AcceptsBookings,
    int BarberLimit);
