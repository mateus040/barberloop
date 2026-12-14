using Cadeira.Domain;

namespace Cadeira.Data.Interfaces;

public interface IAgendaRepository
{
    Task<Appointment?> FindAppointmentAsync(Guid shopId, Guid id, CancellationToken ct);
    Task<Appointment?> FindByRequestKeyAsync(Guid shopId, string key, CancellationToken ct);
    Task<List<Appointment>> ListAppointmentsAsync(Guid shopId, DateTime from, DateTime to, bool restrictToBarber, Guid? barberId, CancellationToken ct);
    Task<Calendar> ReadCalendarAsync(Guid shopId, DateTime from, DateTime to, CancellationToken ct);
    Task<List<Appointment>> ListUpcomingAsync(Guid shopId, DateTime from, Guid? barberId, CancellationToken ct);
    Task<Guid[]> FindOverlappingIdsAsync(Guid shopId, DateTime from, DateTime to, Guid? barberId, CancellationToken ct);
    Task<bool> HasScheduledServicesAsync(Guid shopId, Guid barberId, Guid[] serviceIds, DateTime after, CancellationToken ct);
    Task<List<Shift>> ListShiftsAsync(Guid shopId, CancellationToken ct);
    Task ReplaceShiftsAsync(Guid shopId, Guid? barberId, Shift[] shifts, CancellationToken ct);
    Task<List<Block>> ListActiveBlocksAsync(Guid shopId, DateTime now, CancellationToken ct);
    Task<Block?> FindBlockAsync(Guid shopId, Guid id, CancellationToken ct);
    void Add(Appointment appointment);
    void Add(AppointmentEvent activity);
    void Add(Block block);
    void Remove(Block block);
}
