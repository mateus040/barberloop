using Cadeira.Business.ViewModels;

namespace Cadeira.Business.Interfaces.Services;

public interface IAuthService
{
    Task<(RegisteredShop Shop, StaffIdentity Staff)> RegisterAsync(Register input, CancellationToken ct);
    Task<StaffIdentity?> LoginAsync(Login input, CancellationToken ct);
}
