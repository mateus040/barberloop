namespace Cadeira.Business.ViewModels;

public sealed record Register(string Name, string Slug, string Address, string Email, string Password);
public sealed record Login(string Slug, string Email, string Password);
public readonly record struct StaffIdentity(Guid ShopId, Guid MemberId);
public sealed record RegisteredShop(Guid Id, string Slug, DateTime TrialEndsUtc);
