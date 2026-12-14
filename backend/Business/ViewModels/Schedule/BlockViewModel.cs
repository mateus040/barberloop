using Cadeira.Domain;

namespace Cadeira.Business.ViewModels.Schedule;

public sealed record BlockViewModel(
    Guid Id,
    Guid ShopId,
    Guid? BarberId,
    DateTime StartUtc,
    DateTime EndUtc,
    string Reason)
{
    internal static BlockViewModel From(Block block) =>
        new(block.Id, block.ShopId, block.BarberId, block.StartUtc, block.EndUtc, block.Reason);
}
