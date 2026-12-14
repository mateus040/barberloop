using Cadeira.Business.Interfaces.Services;
using Cadeira.Domain;
using Microsoft.AspNetCore.Identity;

namespace Cadeira.App.Security;

internal sealed class MemberPassword(IPasswordHasher<Member> hasher) : IMemberPassword
{
    public string Hash(Member member, string password) => hasher.HashPassword(member, password);

    public bool Verify(Member member, string password) =>
        hasher.VerifyHashedPassword(member, member.PasswordHash, password) != PasswordVerificationResult.Failed;
}
