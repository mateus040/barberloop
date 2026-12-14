using Cadeira.Business.Exceptions;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.Resources;
using Cadeira.Business.Security;
using Cadeira.Business.Validations;
using Cadeira.Business.Validations.ViewModels.Schedule;
using Cadeira.Business.ViewModels.Schedule;
using Cadeira.Data.Interfaces;
using Cadeira.Domain;
using FluentValidation;

namespace Cadeira.Business.Services;

public sealed class ScheduleService(
    StaffAccess access,
    IShopRepository shops,
    ICatalogRepository catalog,
    IAgendaRepository agenda,
    IValidator<SetScheduleViewModel> scheduleValidator,
    IValidator<CreateBlockViewModel> blockValidator) : IScheduleService
{
    public Task SetScheduleAsync(StaffIdentity staff, SetScheduleViewModel input, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            StaffAccess.RequireOwner(member);
            var shopId = member.ShopId;
            await EnsureBarberExistsAsync(shopId, input.BarberId, ct);
            scheduleValidator.ValidateInput(input);

            var shifts = input.Periods.Select(period => new Shift
            {
                ShopId = shopId,
                BarberId = input.BarberId,
                Day = period.Day,
                Start = period.Start,
                End = period.End
            }).ToArray();

            var now = DateTime.UtcNow;
            var shop = await shops.GetAsync(shopId, ct);
            var zone = TimeZoneInfo.FindSystemTimeZoneById(shop.TimeZone);
            var upcoming = await agenda.ListUpcomingAsync(shopId, now, input.BarberId, ct);
            var affected = upcoming
                .Where(appointment => !FitsSchedule(appointment, shifts, zone))
                .Select(appointment => appointment.Id)
                .ToArray();

            if (affected.Length > 0)
                throw new ScheduleConflictException(ApiMessages.ChangeScheduleWithAppointments, affected);

            await agenda.ReplaceShiftsAsync(shopId, input.BarberId, shifts, ct);
        }, ct);

    public Task<BlockViewModel> AddBlockAsync(StaffIdentity staff, CreateBlockViewModel input, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            StaffAccess.RequireOperations(member);
            await EnsureBarberExistsAsync(member.ShopId, input.BarberId, ct);
            blockValidator.ValidateInput(input);

            var start = input.Start.UtcDateTime;
            var end = input.End.UtcDateTime;
            var affected = await agenda.FindOverlappingIdsAsync(member.ShopId, start, end, input.BarberId, ct);
            if (affected.Length > 0)
                throw new ScheduleConflictException(ApiMessages.BlockWithAppointments, affected);

            blockValidator.Validate(input, options => options.IncludeRuleSets(CreateBlockViewModelValidator.ReasonRuleSet))
                .EnsureValid();

            var block = new Block
            {
                ShopId = member.ShopId,
                BarberId = input.BarberId,
                StartUtc = start,
                EndUtc = end,
                Reason = input.Reason.Trim()
            };

            agenda.Add(block);
            return BlockViewModel.From(block);
        }, ct);

    public Task RemoveBlockAsync(StaffIdentity staff, Guid id, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            StaffAccess.RequireOperations(member);
            var block = await agenda.FindBlockAsync(member.ShopId, id, ct) ?? throw RuleException.NotFound();

            agenda.Remove(block);
        }, ct);

    private async Task EnsureBarberExistsAsync(Guid shopId, Guid? barberId, CancellationToken ct)
    {
        if (barberId is Guid id && await catalog.FindBarberAsync(shopId, id, ct) is null)
            throw RuleException.NotFound();
    }

    private static bool FitsSchedule(Appointment appointment, Shift[] shifts, TimeZoneInfo zone)
    {
        var start = TimeZoneInfo.ConvertTimeFromUtc(appointment.StartUtc, zone);
        var end = TimeZoneInfo.ConvertTimeFromUtc(appointment.EndUtc, zone);

        return shifts.Any(shift => shift.Day == start.DayOfWeek && shift.Start <= TimeOnly.FromDateTime(start) &&
            shift.End >= TimeOnly.FromDateTime(end));
    }
}
