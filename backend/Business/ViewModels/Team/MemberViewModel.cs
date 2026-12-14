using Cadeira.Domain;

namespace Cadeira.Business.ViewModels.Team;

public sealed record MemberViewModel(Guid Id, string Email, string Role, Guid? BarberId)
{
    internal static MemberViewModel From(Member member) =>
        new(member.Id, member.Email, member.Role, member.BarberId);
}
