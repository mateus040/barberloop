namespace Cadeira.Domain;

public sealed class AppointmentEvent : IShopRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ShopId { get; init; }
    public Guid AppointmentId { get; init; }
    public required string Action { get; init; }
    public required string Actor { get; init; }
    public string? Detail { get; init; }
    public DateTime AtUtc { get; init; }
}
