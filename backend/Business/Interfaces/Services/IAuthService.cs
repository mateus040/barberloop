using Cadeira.Business.Security;
using Cadeira.Business.ViewModels.Auth;

namespace Cadeira.Business.Interfaces.Services;

public interface IAuthService
{
    Task<(RegisteredShopViewModel Shop, StaffIdentity Staff)> RegisterAsync(
        RegisterViewModel input, CancellationToken ct);

    Task<StaffIdentity?> LoginAsync(LoginViewModel input, CancellationToken ct);
}
