namespace Cadeira.Domain;

public sealed class Service : IShopRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ShopId { get; init; }
    public required string Name { get; set; }
    public int Minutes { get; set; }
    public decimal Price { get; set; }
    public int BufferMinutes { get; set; }
    public bool Public { get; set; } = true;
}
