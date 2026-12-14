using Cadeira.Domain;

namespace Cadeira.Business.ViewModels.Team;

public sealed record BarberViewModel(Guid Id, Guid ShopId, string Name, bool Active)
{
    internal static BarberViewModel From(Barber barber) =>
        new(barber.Id, barber.ShopId, barber.Name, barber.Active);
}
