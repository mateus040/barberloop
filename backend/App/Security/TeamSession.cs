using System.Security.Claims;
using Cadeira.Business;
using Cadeira.Business.ViewModels;
using Microsoft.AspNetCore.Authentication;

namespace Cadeira.App.Security;

internal static class TeamSession
{
    public const string Scheme = "team";
    private const string ShopClaim = "shop";

    public static Task SignInTeamAsync(this HttpContext context, StaffIdentity staff) => context.SignInAsync(Scheme,
        new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, staff.MemberId.ToString()),
            new Claim(ShopClaim, staff.ShopId.ToString())], Scheme)));

    public static StaffIdentity GetStaff(this ClaimsPrincipal user)
    {
        if (!Guid.TryParse(user.FindFirstValue(ShopClaim), out var shopId) ||
            !Guid.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var memberId))
            throw new RuleException("forbidden", "Seu perfil não permite esta ação.", 403);
        return new(shopId, memberId);
    }
}
