using Cadeira.Business.Security;
using Cadeira.Business.ViewModels.Subscriptions;

namespace Cadeira.Business.Interfaces.Services;

public interface ISubscriptionService
{
    Task<PlanViewModel> GetAsync(StaffIdentity staff, CancellationToken ct);
    Task<PlanCancellationViewModel> CancelAsync(StaffIdentity staff, CancellationToken ct);
    Task<SubscriptionViewModel> SimulateAsync(StaffIdentity staff, SimulatePlanViewModel input, CancellationToken ct);
}
