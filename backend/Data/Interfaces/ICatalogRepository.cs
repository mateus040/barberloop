using Cadeira.Domain;

namespace Cadeira.Data.Interfaces;

public interface ICatalogRepository
{
    Task<List<Barber>> ListBarbersAsync(Guid shopId, bool activeOnly, CancellationToken ct);
    Task<Barber?> FindBarberAsync(Guid shopId, Guid id, CancellationToken ct);
    Task<int> CountActiveBarbersAsync(Guid shopId, CancellationToken ct);
    Task<List<Service>> ListServicesAsync(Guid shopId, bool publicOnly, CancellationToken ct);
    Task<Service?> FindServiceAsync(Guid shopId, Guid id, bool publicOnly, CancellationToken ct);
    Task<int> CountServicesAsync(Guid shopId, Guid[] ids, CancellationToken ct);
    Task<List<Qualification>> ListQualificationsAsync(Guid shopId, Guid? barberId, CancellationToken ct);
    Task<List<Guid>> ListEligibleBarbersAsync(Guid shopId, Guid serviceId, Guid? barberId, CancellationToken ct);
    Task<bool> IsEligibleAsync(Guid shopId, Guid serviceId, Guid barberId, CancellationToken ct);
    void Add(Barber barber);
    void Add(Service service);
    void UpdateQualifications(IEnumerable<Qualification> removed, IEnumerable<Qualification> added);
}
