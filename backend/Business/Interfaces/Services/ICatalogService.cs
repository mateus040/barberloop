using Cadeira.Business.Security;
using Cadeira.Business.ViewModels.Catalog;

namespace Cadeira.Business.Interfaces.Services;

public interface ICatalogService
{
    Task<PanelCatalogViewModel> GetCatalogAsync(StaffIdentity staff, CancellationToken ct);
    Task<ServiceViewModel> AddServiceAsync(StaffIdentity staff, SaveServiceViewModel input, CancellationToken ct);

    Task<ServiceViewModel> UpdateServiceAsync(
        StaffIdentity staff, Guid id, SaveServiceViewModel input, CancellationToken ct);

    Task QualifyAsync(StaffIdentity staff, Guid barberId, Guid[] services, CancellationToken ct);
}
