namespace Cadeira.Domain;

public sealed class Appointment : IShopRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ShopId { get; init; }
    public Guid BarberId { get; set; }
    public Guid ServiceId { get; init; }
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public required string ServiceName { get; init; }
    public int Minutes { get; init; }
    public int BufferMinutes { get; init; }
    public decimal Price { get; init; }
    public required string CustomerName { get; init; }
    public required string Contact { get; init; }
    public required string ManageTokenHash { get; init; }
    public string? RequestKey { get; init; }
    public string? RequestHash { get; init; }
    public AppointmentStatus Status { get; set; }
    public bool PresenceConfirmed { get; set; }
}
