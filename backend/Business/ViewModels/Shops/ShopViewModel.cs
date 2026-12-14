using Cadeira.Domain;

namespace Cadeira.Business.ViewModels.Shops;

public sealed record ShopViewModel(
    Guid Id,
    string Name,
    string Slug,
    string Address,
    string TimeZone,
    bool Published,
    bool Paused,
    DateTime TrialEndsUtc)
{
    internal static ShopViewModel From(Shop shop) => new(
        shop.Id, shop.Name, shop.Slug, shop.Address, shop.TimeZone, shop.Published, shop.Paused, shop.TrialEndsUtc);
}
