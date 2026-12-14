using System.Globalization;
using System.Resources;

namespace Cadeira.Business.Resources;

public static class ApiMessages
{
    private static readonly ResourceManager Resources = new(typeof(ApiMessages));

    public static string NotFound => Get(nameof(NotFound));
    public static string Forbidden => Get(nameof(Forbidden));
    public static string AgendaChanged => Get(nameof(AgendaChanged));
    public static string DuplicateRecord => Get(nameof(DuplicateRecord));
    public static string InvalidTransition => Get(nameof(InvalidTransition));
    public static string CancellationTooLate => Get(nameof(CancellationTooLate));
    public static string CannotConfirm => Get(nameof(CannotConfirm));
    public static string IdempotencyKeyReused => Get(nameof(IdempotencyKeyReused));
    public static string BookingsPaused => Get(nameof(BookingsPaused));
    public static string RescheduleBookingsPaused => Get(nameof(RescheduleBookingsPaused));
    public static string SlotUnavailable => Get(nameof(SlotUnavailable));
    public static string CannotReschedule => Get(nameof(CannotReschedule));
    public static string RescheduleSlotUnavailable => Get(nameof(RescheduleSlotUnavailable));
    public static string PublishRequiresAvailability => Get(nameof(PublishRequiresAvailability));
    public static string BarberLimit(int limit) =>
        string.Format(CultureInfo.CurrentCulture, Get(nameof(BarberLimit)), limit);

    public static string DeactivateBarberWithAppointments => Get(nameof(DeactivateBarberWithAppointments));
    public static string ReceptionRequiresTeam => Get(nameof(ReceptionRequiresTeam));
    public static string RemoveQualificationWithAppointments => Get(nameof(RemoveQualificationWithAppointments));
    public static string ChangeScheduleWithAppointments => Get(nameof(ChangeScheduleWithAppointments));
    public static string BlockWithAppointments => Get(nameof(BlockWithAppointments));
    public static string SoloRequiresOneBarber => Get(nameof(SoloRequiresOneBarber));
    public static string SoloRequiresNoReception => Get(nameof(SoloRequiresNoReception));

    private static string Get(string key) =>
        Resources.GetString(key) ?? throw new MissingManifestResourceException(key);
}
