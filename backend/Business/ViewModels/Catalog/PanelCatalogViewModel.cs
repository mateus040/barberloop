using Cadeira.Business.ViewModels.Schedule;
using Cadeira.Business.ViewModels.Team;

namespace Cadeira.Business.ViewModels.Catalog;

public sealed record PanelCatalogViewModel(
    IReadOnlyList<BarberViewModel> Barbers,
    IReadOnlyList<ServiceViewModel> Services,
    IReadOnlyList<QualificationViewModel> Qualifications,
    IReadOnlyList<ShiftViewModel> Schedules,
    IReadOnlyList<BlockViewModel> Blocks);
