using Cadeira.Business.Exceptions;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.Resources;
using Cadeira.Business.Rules;
using Cadeira.Business.Security;
using Cadeira.Business.Validations;
using Cadeira.Business.ViewModels.Team;
using Cadeira.Data.Interfaces;
using Cadeira.Domain;
using FluentValidation;

namespace Cadeira.Business.Services;

public sealed class TeamService(
    StaffAccess access,
    IShopRepository shops,
    ICatalogRepository catalog,
    IAgendaRepository agenda,
    IMemberPassword passwords,
    IValidator<CreateBarberViewModel> createBarberValidator,
    IValidator<UpdateBarberViewModel> updateBarberValidator,
    IValidator<CreateMemberViewModel> createMemberValidator) : ITeamService
{
    public Task<BarberViewModel> AddBarberAsync(StaffIdentity staff, CreateBarberViewModel input, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            StaffAccess.RequireOwner(member);
            await EnsureBarberLimitAsync(member.ShopId, ct);
            createBarberValidator.ValidateInput(input);

            var barber = new Barber { ShopId = member.ShopId, Name = input.Name.Trim() };
            catalog.Add(barber);
            return BarberViewModel.From(barber);
        }, ct);

    public Task<BarberViewModel> UpdateBarberAsync(
        StaffIdentity staff, Guid id, UpdateBarberViewModel input, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            StaffAccess.RequireOwner(member);
            var barber = await catalog.FindBarberAsync(member.ShopId, id, ct) ?? throw RuleException.NotFound();

            if (input.Active && !barber.Active)
                await EnsureBarberLimitAsync(member.ShopId, ct);

            if (!input.Active && barber.Active)
            {
                var affected = await agenda.ListUpcomingAsync(member.ShopId, DateTime.UtcNow, id, ct);
                if (affected.Count != 0)
                    throw new ScheduleConflictException(
                        ApiMessages.DeactivateBarberWithAppointments, affected.Select(x => x.Id).ToArray());
            }

            updateBarberValidator.ValidateInput(input);
            barber.Name = input.Name.Trim();
            barber.Active = input.Active;

            return BarberViewModel.From(barber);
        }, ct);

    public Task<MemberViewModel> AddMemberAsync(StaffIdentity staff, CreateMemberViewModel input, CancellationToken ct) =>
        access.WriteAsync(staff, async owner =>
        {
            StaffAccess.RequireOwner(owner);
            createMemberValidator.ValidateInput(input);

            if (input.Role == "Barber")
            {
                var barberId = input.BarberId ?? throw RuleException.NotFound();
                _ = await catalog.FindBarberAsync(owner.ShopId, barberId, ct) ?? throw RuleException.NotFound();
            }

            var subscription = await shops.FindSubscriptionAsync(owner.ShopId, ct);
            if (input.Role == "Reception" && subscription?.Plan == Plan.Solo)
                throw RuleException.Conflict(ApiMessages.ReceptionRequiresTeam);

            var member = new Member
            {
                ShopId = owner.ShopId,
                Email = input.Email.Trim().ToLowerInvariant(),
                Role = input.Role,
                BarberId = input.BarberId,
                PasswordHash = ""
            };

            member.PasswordHash = passwords.Hash(member, input.Password);
            shops.Add(member);
            return MemberViewModel.From(member);
        }, ct);

    public Task RemoveMemberAsync(StaffIdentity staff, Guid id, CancellationToken ct) =>
        access.WriteAsync(staff, async owner =>
        {
            StaffAccess.RequireOwner(owner);
            var member = await shops.FindMemberAsync(owner.ShopId, id, ct);
            if (member is null || member.Role == "Owner") throw RuleException.NotFound();

            shops.Remove(member);
        }, ct);

    private async Task EnsureBarberLimitAsync(Guid shopId, CancellationToken ct)
    {
        var limit = AgendaRules.BarberLimit(await shops.FindSubscriptionAsync(shopId, ct));
        if (await catalog.CountActiveBarbersAsync(shopId, ct) >= limit)
            throw RuleException.Conflict(ApiMessages.BarberLimit(limit));
    }
}
