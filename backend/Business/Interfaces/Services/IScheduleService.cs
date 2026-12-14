using Cadeira.Business.Security;
using Cadeira.Business.ViewModels.Schedule;

namespace Cadeira.Business.Interfaces.Services;

public interface IScheduleService
{
    Task SetScheduleAsync(StaffIdentity staff, SetScheduleViewModel input, CancellationToken ct);
    Task<BlockViewModel> AddBlockAsync(StaffIdentity staff, CreateBlockViewModel input, CancellationToken ct);
    Task RemoveBlockAsync(StaffIdentity staff, Guid id, CancellationToken ct);
}
