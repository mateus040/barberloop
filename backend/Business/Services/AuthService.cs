using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.Validations;
using Cadeira.Business.ViewModels;
using Cadeira.Data.Interfaces;
using Cadeira.Domain;

namespace Cadeira.Business.Services;

public sealed class AuthService(IShopRepository shops, IShopUnitOfWork unitOfWork, IMemberPassword passwords) : IAuthService
{
    public async Task<(RegisteredShop Shop, StaffIdentity Staff)> RegisterAsync(Register input, CancellationToken ct)
    {
        Guard.Slug(input.Slug);
        var email = Guard.Credentials(input.Email, input.Password);
        var shop = new Shop
        {
            Name = Guard.Required(input.Name, 100), Slug = input.Slug,
            Address = Guard.Required(input.Address, 250), TrialEndsUtc = DateTime.UtcNow.AddDays(14)
        };
        var member = new Member { ShopId = shop.Id, Email = email, PasswordHash = "" };
        member.PasswordHash = passwords.Hash(member, input.Password);
        shops.Add(shop, member);
        await unitOfWork.SaveChangesAsync(ct);
        return (new(shop.Id, shop.Slug, shop.TrialEndsUtc), new(shop.Id, member.Id));
    }

    public async Task<StaffIdentity?> LoginAsync(Login input, CancellationToken ct)
    {
        Guard.Slug(input.Slug);
        var email = Guard.Credentials(input.Email, input.Password);
        var shop = await shops.FindBySlugAsync(input.Slug, false, ct);
        var member = shop is null ? null : await shops.FindMemberByEmailAsync(shop.Id, email, ct);
        return member is not null && passwords.Verify(member, input.Password) ? new(member.ShopId, member.Id) : null;
    }
}
