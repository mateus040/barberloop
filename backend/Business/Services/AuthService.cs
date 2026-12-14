using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.Security;
using Cadeira.Business.Validations;
using Cadeira.Business.ViewModels.Auth;
using Cadeira.Data.Interfaces;
using Cadeira.Domain;
using FluentValidation;

namespace Cadeira.Business.Services;

public sealed class AuthService(
    IShopRepository shops,
    IShopUnitOfWork unitOfWork,
    IMemberPassword passwords,
    IValidator<RegisterViewModel> registerValidator,
    IValidator<LoginViewModel> loginValidator) : IAuthService
{
    public async Task<(RegisteredShopViewModel Shop, StaffIdentity Staff)> RegisterAsync(
        RegisterViewModel input, CancellationToken ct)
    {
        registerValidator.ValidateInput(input);

        var shop = new Shop
        {
            Name = input.Name.Trim(),
            Slug = input.Slug,
            Address = input.Address.Trim(),
            TrialEndsUtc = DateTime.UtcNow.AddDays(14)
        };
        var member = new Member { ShopId = shop.Id, Email = input.Email.Trim().ToLowerInvariant(), PasswordHash = "" };
        member.PasswordHash = passwords.Hash(member, input.Password);

        shops.Add(shop, member);
        await unitOfWork.SaveChangesAsync(ct);
        return (new(shop.Id, shop.Slug, shop.TrialEndsUtc), new(shop.Id, member.Id));
    }

    public async Task<StaffIdentity?> LoginAsync(LoginViewModel input, CancellationToken ct)
    {
        loginValidator.ValidateInput(input);

        var email = input.Email.Trim().ToLowerInvariant();
        var shop = await shops.FindBySlugAsync(input.Slug, false, ct);
        var member = shop is null ? null : await shops.FindMemberByEmailAsync(shop.Id, email, ct);
        return member is not null && passwords.Verify(member, input.Password) ? new(member.ShopId, member.Id) : null;
    }
}
