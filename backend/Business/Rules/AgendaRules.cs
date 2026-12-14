using Cadeira.Business.Exceptions;
using Cadeira.Business.Resources;
using Cadeira.Business.ViewModels.Schedule;
using Cadeira.Domain;

namespace Cadeira.Business.Rules;

internal static class AgendaRules
{
    public static bool Overlap(DateTime a, DateTime b, DateTime c, DateTime d) => a < d && c < b;
    public static bool Occupies(Appointment appointment) =>
        appointment.Status is AppointmentStatus.Scheduled or AppointmentStatus.InProgress or AppointmentStatus.Completed;

    public static bool CanBook(Shop shop, Subscription? subscription, DateTime now) =>
        subscription is null ? now < shop.TrialEndsUtc :
        now < subscription.PaidThroughUtc.AddDays(subscription.StopAtPeriodEnd ? 0 : 7);

    public static int BarberLimit(Subscription? subscription) => subscription?.Plan == Plan.Solo ? 1 : 5;

    public static bool IsBookingDateSupported(DateTime start)
    {
        var now = DateTime.UtcNow;
        return start >= now.AddDays(-1) && start <= now.AddYears(1);
    }

    public static void EnsureBookingDate(DateTime start)
    {
        if (!IsBookingDateSupported(start))
            throw new RuleException("invalid_date", ValidationMessages.InvalidDate);
    }

    public static bool Fits(
        Shop shop, Calendar calendar, Guid barber, DateTime start, int minutes, DateTime now, bool online,
        Guid? ignore = null)
    {
        if (start < now || (online && start < now.AddHours(2))) return false;
        var zone = TimeZoneInfo.FindSystemTimeZoneById(shop.TimeZone);
        var local = TimeZoneInfo.ConvertTimeFromUtc(start, zone);
        var end = start.AddMinutes(minutes);
        var localEnd = TimeZoneInfo.ConvertTimeFromUtc(end, zone);
        if (local.Date != localEnd.Date ||
            (online && local.Date >= TimeZoneInfo.ConvertTimeFromUtc(now, zone).Date.AddDays(30))) return false;
        if (online && (local.Minute % 15 != 0 || local.Ticks % TimeSpan.TicksPerMinute != 0)) return false;
        bool Within(Guid? id) => calendar.Shifts.Any(s => s.BarberId == id && s.Day == local.DayOfWeek &&
            s.Start <= TimeOnly.FromDateTime(local) && s.End >= TimeOnly.FromDateTime(localEnd));
        return Within(null) && Within(barber) &&
            !calendar.Blocks.Any(block => (block.BarberId == null || block.BarberId == barber) &&
                Overlap(start, end, block.StartUtc, block.EndUtc)) &&
            !calendar.Appointments.Any(appointment =>
                appointment.Id != ignore && appointment.BarberId == barber && Occupies(appointment) &&
                Overlap(start, end, appointment.StartUtc, appointment.EndUtc));
    }

    public static IReadOnlyList<SlotViewModel> Slots(
        Shop shop, Calendar calendar, IEnumerable<Guid> barbers, DateOnly day, int minutes, DateTime now)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(shop.TimeZone);
        var slots = new List<SlotViewModel>();
        var professionals = barbers.Order().ToArray();
        for (var minute = 0; minute < 1440; minute += 15)
        {
            var local = day.ToDateTime(TimeOnly.MinValue).AddMinutes(minute);
            if (zone.IsInvalidTime(local) || zone.IsAmbiguousTime(local)) continue;
            var utc = TimeZoneInfo.ConvertTimeToUtc(local, zone);
            foreach (var barber in professionals)
                if (Fits(shop, calendar, barber, utc, minutes, now, true)) slots.Add(new(barber, utc));
        }
        return slots;
    }

    public static void Transition(Appointment a, AppointmentStatus next, DateTime now)
    {
        var allowed = (a.Status, next) switch
        {
            (AppointmentStatus.Scheduled, AppointmentStatus.InProgress) => now >= a.StartUtc,
            (AppointmentStatus.Scheduled, AppointmentStatus.Cancelled) => true,
            (AppointmentStatus.Scheduled, AppointmentStatus.NoShow) => now >= a.StartUtc.AddMinutes(10),
            (AppointmentStatus.InProgress, AppointmentStatus.Completed) => true,
            _ => false
        };
        if (!allowed) throw new RuleException("invalid_transition", ApiMessages.InvalidTransition, 409);
        a.Status = next;
    }
}
