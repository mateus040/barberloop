using Cadeira.Data.Interfaces;
using Cadeira.Domain;
using Microsoft.EntityFrameworkCore;

namespace Cadeira.Data.Repository;

public sealed class ShopRepository(ShopDb db) : IShopRepository
{
    public Task<Shop> GetAsync(Guid shopId, CancellationToken ct) =>
        db.Shops.SingleAsync(x => x.Id == shopId, ct);

    public Task<Shop?> FindBySlugAsync(string slug, bool publishedOnly, CancellationToken ct) =>
        db.Shops.AsNoTracking().SingleOrDefaultAsync(x => x.Slug == slug && (!publishedOnly || x.Published), ct);

    public Task<Member?> FindMemberAsync(Guid shopId, Guid memberId, CancellationToken ct) =>
        db.ForShop<Member>(shopId).SingleOrDefaultAsync(x => x.Id == memberId, ct);

    public Task<Member?> FindMemberByEmailAsync(Guid shopId, string email, CancellationToken ct) =>
        db.ForShop<Member>(shopId).SingleOrDefaultAsync(x => x.Email == email, ct);

    public Task<bool> HasReceptionAsync(Guid shopId, CancellationToken ct) =>
        db.ForShop<Member>(shopId).AnyAsync(x => x.Role == "Reception", ct);

    public Task<Subscription?> FindSubscriptionAsync(Guid shopId, CancellationToken ct) =>
        db.ForShop<Subscription>(shopId).SingleOrDefaultAsync(ct);

    public void Add(Shop shop, Member owner) => db.AddRange(shop, owner);
    public void Add(Member member) => db.Add(member);
    public void Add(Subscription subscription) => db.Add(subscription);
    public void Remove(Member member) => db.Remove(member);
}
