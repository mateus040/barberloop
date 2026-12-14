using Cadeira.Business.Exceptions;
using Cadeira.Business.Security;
using Cadeira.Data.Interfaces;
using Cadeira.Domain;

namespace Cadeira.Business.Services;

public sealed class StaffAccess(IShopRepository shops, IShopUnitOfWork unitOfWork)
{
    public async Task<Member> GetAsync(StaffIdentity staff, CancellationToken ct) =>
        await shops.FindMemberAsync(staff.ShopId, staff.MemberId, ct) ?? throw RuleException.Forbidden();

    public static void RequireOwner(Member member)
    {
        if (member.Role != "Owner") throw RuleException.Forbidden();
    }

    public static void RequireOperations(Member member)
    {
        if (member.Role == "Barber") throw RuleException.Forbidden();
    }

    public static void RequireAppointmentScope(Member member, Guid barberId)
    {
        if (member.Role == "Barber" && member.BarberId != barberId) throw RuleException.NotFound();
    }

    public async Task<T> WriteAsync<T>(StaffIdentity staff, Func<Member, Task<T>> work, CancellationToken ct)
    {
        var member = await GetAsync(staff, ct);
        return await unitOfWork.InTransactionAsync(member.ShopId, () => work(member), ct);
    }

    public async Task WriteAsync(StaffIdentity staff, Func<Member, Task> work, CancellationToken ct)
    {
        var member = await GetAsync(staff, ct);
        await unitOfWork.InTransactionAsync(member.ShopId, () => work(member), ct);
    }
}
