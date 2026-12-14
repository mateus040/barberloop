namespace Cadeira.Domain;

public sealed class Subscription : IShopRecord
{
    public Guid ShopId { get; init; }
    public Plan Plan { get; set; }
    public DateTime PaidThroughUtc { get; set; }
    public bool StopAtPeriodEnd { get; set; }
}
