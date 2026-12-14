using Cadeira.Business.ViewModels;
using Cadeira.Domain;

namespace Cadeira.Business.Interfaces.Services;

public interface ICatalogService
{
    Task<PanelShop> GetShopAsync(StaffIdentity staff, CancellationToken ct);
    Task<Shop> UpdateShopAsync(StaffIdentity staff, ShopEdit input, CancellationToken ct);
    Task<PanelCatalog> GetCatalogAsync(StaffIdentity staff, CancellationToken ct);
    Task<Barber> AddBarberAsync(StaffIdentity staff, BarberInput input, CancellationToken ct);
    Task<Barber> UpdateBarberAsync(StaffIdentity staff, Guid id, BarberEdit input, CancellationToken ct);
    Task<MemberView> AddMemberAsync(StaffIdentity staff, MemberInput input, CancellationToken ct);
    Task RemoveMemberAsync(StaffIdentity staff, Guid id, CancellationToken ct);
    Task<Service> AddServiceAsync(StaffIdentity staff, ServiceInput input, CancellationToken ct);
    Task<Service> UpdateServiceAsync(StaffIdentity staff, Guid id, ServiceInput input, CancellationToken ct);
    Task QualifyAsync(StaffIdentity staff, Guid barberId, Guid[] services, CancellationToken ct);
    Task SetScheduleAsync(StaffIdentity staff, ShiftInput input, CancellationToken ct);
    Task<Block> AddBlockAsync(StaffIdentity staff, BlockInput input, CancellationToken ct);
    Task RemoveBlockAsync(StaffIdentity staff, Guid id, CancellationToken ct);
}
