using Cadeira.Business.ViewModels;
using Cadeira.Domain;

namespace Cadeira.Business.Interfaces.Services;

public interface ISubscriptionService
{
    Task<PlanView> GetAsync(StaffIdentity staff, CancellationToken ct);
    Task<PlanCancellation> CancelAsync(StaffIdentity staff, CancellationToken ct);
    Task<Subscription> SimulateAsync(StaffIdentity staff, PlanInput input, CancellationToken ct);
}
