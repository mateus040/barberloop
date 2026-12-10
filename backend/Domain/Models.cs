namespace Cadeira.Domain;

public sealed class Shop
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public required string Slug { get; init; }
    public required string Address { get; set; }
    public string TimeZone { get; set; } = "America/Sao_Paulo";
    public bool Published { get; set; }
    public bool Paused { get; set; }
    public DateTime TrialEndsUtc { get; init; }
}

public interface IShopRecord { Guid ShopId { get; } }

public sealed class Member : IShopRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ShopId { get; init; }
    public required string Email { get; init; }
    public required string PasswordHash { get; set; }
    public string Role { get; init; } = "Owner";
    public Guid? BarberId { get; init; }
}
public sealed class Barber : IShopRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ShopId { get; init; }
    public required string Name { get; set; }
    public bool Active { get; set; } = true;
}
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
public sealed class Qualification : IShopRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ShopId { get; init; }
    public Guid BarberId { get; init; }
    public Guid ServiceId { get; init; }
}
public sealed class Shift : IShopRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ShopId { get; init; }
    public Guid? BarberId { get; init; }
    public DayOfWeek Day { get; init; }
    public TimeOnly Start { get; init; }
    public TimeOnly End { get; init; }
}
public sealed class Block : IShopRecord
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ShopId { get; init; }
    public Guid? BarberId { get; init; }
    public DateTime StartUtc { get; init; }
    public DateTime EndUtc { get; init; }
    public required string Reason { get; init; }
}
public enum AppointmentStatus { Scheduled, InProgress, Completed, Cancelled, NoShow }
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
public enum Plan { Solo, Team }
public sealed class Subscription : IShopRecord
{
    public Guid ShopId { get; init; }
    public Plan Plan { get; set; }
    public DateTime PaidThroughUtc { get; set; }
    public bool StopAtPeriodEnd { get; set; }
}
