using Cadeira.Data.Interfaces;
using Cadeira.Domain;
using Microsoft.EntityFrameworkCore;

namespace Cadeira.Data.Repository;

public sealed class CatalogRepository(ShopDb db) : ICatalogRepository
{
    public Task<List<Barber>> ListBarbersAsync(Guid shopId, bool activeOnly, CancellationToken ct) =>
        db.ForShop<Barber>(shopId).Where(x => !activeOnly || x.Active).ToListAsync(ct);

    public Task<Barber?> FindBarberAsync(Guid shopId, Guid id, CancellationToken ct) =>
        db.ForShop<Barber>(shopId).SingleOrDefaultAsync(x => x.Id == id, ct);

    public Task<int> CountActiveBarbersAsync(Guid shopId, CancellationToken ct) =>
        db.ForShop<Barber>(shopId).CountAsync(x => x.Active, ct);

    public Task<List<Service>> ListServicesAsync(Guid shopId, bool publicOnly, CancellationToken ct) =>
        db.ForShop<Service>(shopId).Where(x => !publicOnly || x.Public).ToListAsync(ct);

    public Task<Service?> FindServiceAsync(Guid shopId, Guid id, bool publicOnly, CancellationToken ct) =>
        db.ForShop<Service>(shopId).SingleOrDefaultAsync(x => x.Id == id && (!publicOnly || x.Public), ct);

    public Task<int> CountServicesAsync(Guid shopId, Guid[] ids, CancellationToken ct) =>
        db.ForShop<Service>(shopId).CountAsync(x => ids.Contains(x.Id), ct);

    public Task<List<Qualification>> ListQualificationsAsync(Guid shopId, Guid? barberId, CancellationToken ct) =>
        db.ForShop<Qualification>(shopId).Where(x => barberId == null || x.BarberId == barberId).ToListAsync(ct);

    public Task<List<Guid>> ListEligibleBarbersAsync(Guid shopId, Guid serviceId, Guid? barberId, CancellationToken ct) =>
        EligibleBarbers(shopId, serviceId, barberId).ToListAsync(ct);

    public Task<bool> IsEligibleAsync(Guid shopId, Guid serviceId, Guid barberId, CancellationToken ct) =>
        EligibleBarbers(shopId, serviceId, barberId).AnyAsync(ct);

    private IQueryable<Guid> EligibleBarbers(Guid shopId, Guid serviceId, Guid? barberId) =>
        from q in db.ForShop<Qualification>(shopId)
        join b in db.ForShop<Barber>(shopId) on q.BarberId equals b.Id
        where q.ServiceId == serviceId && b.Active && (barberId == null || b.Id == barberId)
        select b.Id;

    public void Add(Barber barber) => db.Add(barber);
    public void Add(Service service) => db.Add(service);

    public void UpdateQualifications(IEnumerable<Qualification> removed, IEnumerable<Qualification> added)
    {
        db.RemoveRange(removed);
        db.AddRange(added);
    }
}
