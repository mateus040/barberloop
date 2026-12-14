namespace Cadeira.Business.Security;

public readonly record struct StaffIdentity(Guid ShopId, Guid MemberId);
