using Cadeira.Business.Security;
using Cadeira.Business.ViewModels.Team;

namespace Cadeira.Business.Interfaces.Services;

public interface ITeamService
{
    Task<BarberViewModel> AddBarberAsync(StaffIdentity staff, CreateBarberViewModel input, CancellationToken ct);
    Task<BarberViewModel> UpdateBarberAsync(StaffIdentity staff, Guid id, UpdateBarberViewModel input, CancellationToken ct);
    Task<MemberViewModel> AddMemberAsync(StaffIdentity staff, CreateMemberViewModel input, CancellationToken ct);
    Task RemoveMemberAsync(StaffIdentity staff, Guid id, CancellationToken ct);
}
