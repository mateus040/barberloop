namespace Cadeira.Domain;

public sealed class Qualification : IShopRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ShopId { get; init; }
    public Guid BarberId { get; init; }
    public Guid ServiceId { get; init; }
}
