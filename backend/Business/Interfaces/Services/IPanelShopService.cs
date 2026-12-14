using Cadeira.Business.Security;
using Cadeira.Business.ViewModels.Shops;

namespace Cadeira.Business.Interfaces.Services;

public interface IPanelShopService
{
    Task<PanelShopViewModel> GetAsync(StaffIdentity staff, CancellationToken ct);
    Task<ShopViewModel> UpdateAsync(StaffIdentity staff, UpdateShopViewModel input, CancellationToken ct);
}
