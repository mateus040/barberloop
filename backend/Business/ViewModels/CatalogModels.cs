using Cadeira.Domain;

namespace Cadeira.Business.ViewModels;

public sealed record ShopEdit(string Name, string Address, bool Published, bool Paused);
public sealed record BarberInput(string Name);
public sealed record BarberEdit(string Name, bool Active);
public sealed record MemberInput(string Email, string Password, string Role, Guid? BarberId);
public sealed record ServiceInput(string Name, int Minutes, decimal Price, int BufferMinutes, bool Public = true);
public sealed record ShiftInput(Guid? BarberId, ShiftPeriod[] Periods);
public sealed record ShiftPeriod(DayOfWeek Day, TimeOnly Start, TimeOnly End);
public sealed record BlockInput(Guid? BarberId, DateTimeOffset Start, DateTimeOffset End, string Reason);
public sealed record PlanInput(Plan Plan);

public sealed record PanelShop(Shop Shop, string Role, Guid? BarberId);
public sealed record PanelCatalog(IReadOnlyList<Barber> Barbers, IReadOnlyList<Service> Services,
    IReadOnlyList<Qualification> Qualifications, IReadOnlyList<Shift> Schedules, IReadOnlyList<Block> Blocks);
public sealed record MemberView(Guid Id, string Email, string Role, Guid? BarberId);
public sealed record PlanView(DateTime TrialEndsUtc, Subscription? Subscription, bool AcceptsBookings, int BarberLimit);
public sealed record PlanCancellation(DateTime EndsAt);

public sealed record PublicShop(string Name, string Slug, string Address, string TimeZone,
    IReadOnlyList<PublicService> Services, IReadOnlyList<PublicBarber> Barbers, bool AcceptingBookings);
public sealed record PublicService(Guid Id, string Name, decimal Price, int Minutes);
public sealed record PublicBarber(Guid Id, string Name);
