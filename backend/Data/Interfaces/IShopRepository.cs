using Cadeira.Domain;

namespace Cadeira.Data.Interfaces;

public interface IShopRepository
{
    Task<Shop> GetAsync(Guid shopId, CancellationToken ct);
    Task<Shop?> FindBySlugAsync(string slug, bool publishedOnly, CancellationToken ct);
    Task<Member?> FindMemberAsync(Guid shopId, Guid memberId, CancellationToken ct);
    Task<Member?> FindMemberByEmailAsync(Guid shopId, string email, CancellationToken ct);
    Task<bool> HasReceptionAsync(Guid shopId, CancellationToken ct);
    Task<Subscription?> FindSubscriptionAsync(Guid shopId, CancellationToken ct);
    void Add(Shop shop, Member owner);
    void Add(Member member);
    void Add(Subscription subscription);
    void Remove(Member member);
}
