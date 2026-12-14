using Cadeira.Business.ViewModels;

namespace Cadeira.Business.Interfaces.Services;

public interface IPublicShopService
{
    Task<PublicShop> GetAsync(string slug, CancellationToken ct);
    Task<IReadOnlyList<Slot>> CheckAvailabilityAsync(string slug, Guid serviceId, DateOnly date, Guid? barberId, CancellationToken ct);
}
