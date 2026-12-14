namespace Cadeira.Domain;

public sealed class Barber : IShopRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ShopId { get; init; }
    public required string Name { get; set; }
    public bool Active { get; set; } = true;
}
