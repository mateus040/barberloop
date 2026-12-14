using Cadeira.Business.ViewModels.Schedule;
using Cadeira.Business.ViewModels.Shops;

namespace Cadeira.Business.Interfaces.Services;

public interface IPublicShopService
{
    Task<PublicShopViewModel> GetAsync(string slug, CancellationToken ct);

    Task<IReadOnlyList<SlotViewModel>> CheckAvailabilityAsync(
        string slug, Guid serviceId, DateOnly date, Guid? barberId, CancellationToken ct);
}
