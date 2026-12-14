namespace Cadeira.Business.ViewModels.Shops;

public sealed record PublicShopViewModel(
    string Name,
    string Slug,
    string Address,
    string TimeZone,
    IReadOnlyList<PublicServiceViewModel> Services,
    IReadOnlyList<PublicBarberViewModel> Barbers,
    bool AcceptingBookings);

public sealed record PublicServiceViewModel(Guid Id, string Name, decimal Price, int Minutes);

public sealed record PublicBarberViewModel(Guid Id, string Name);
