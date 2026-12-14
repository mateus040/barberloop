using Cadeira.Data.Interfaces;
using Cadeira.Domain;
using Microsoft.EntityFrameworkCore;

namespace Cadeira.Data.Repository;

public sealed class AgendaRepository(ShopDb db) : IAgendaRepository
{
    public Task<Appointment?> FindAppointmentAsync(Guid shopId, Guid id, CancellationToken ct) =>
        db.ForShop<Appointment>(shopId).SingleOrDefaultAsync(x => x.Id == id, ct);

    public Task<Appointment?> FindByRequestKeyAsync(Guid shopId, string key, CancellationToken ct) =>
        db.ForShop<Appointment>(shopId).SingleOrDefaultAsync(x => x.RequestKey == key, ct);

    public Task<List<Appointment>> ListAppointmentsAsync(Guid shopId, DateTime from, DateTime to, bool restrictToBarber, Guid? barberId, CancellationToken ct) =>
        db.ForShop<Appointment>(shopId).Where(x => x.StartUtc >= from && x.StartUtc < to &&
            (!restrictToBarber || x.BarberId == barberId)).OrderBy(x => x.StartUtc).ToListAsync(ct);

    public async Task<Calendar> ReadCalendarAsync(Guid shopId, DateTime from, DateTime to, CancellationToken ct) =>
        new(await ListShiftsAsync(shopId, ct),
            await db.ForShop<Block>(shopId).Where(x => x.StartUtc < to && x.EndUtc > from).ToListAsync(ct),
            await db.ForShop<Appointment>(shopId).Where(x => x.StartUtc < to && x.EndUtc > from).ToListAsync(ct));

    public Task<List<Appointment>> ListUpcomingAsync(Guid shopId, DateTime from, Guid? barberId, CancellationToken ct) =>
        ActiveAppointments(shopId, from, barberId).ToListAsync(ct);

    public Task<Guid[]> FindOverlappingIdsAsync(Guid shopId, DateTime from, DateTime to, Guid? barberId, CancellationToken ct) =>
        ActiveAppointments(shopId, from, barberId).Where(x => x.StartUtc < to).Select(x => x.Id).ToArrayAsync(ct);

    private IQueryable<Appointment> ActiveAppointments(Guid shopId, DateTime from, Guid? barberId) =>
        db.ForShop<Appointment>(shopId).Where(x => x.EndUtc > from && (barberId == null || x.BarberId == barberId) &&
            (x.Status == AppointmentStatus.Scheduled || x.Status == AppointmentStatus.InProgress));

    public Task<bool> HasScheduledServicesAsync(Guid shopId, Guid barberId, Guid[] serviceIds, DateTime after, CancellationToken ct) =>
        db.ForShop<Appointment>(shopId).AnyAsync(x => x.BarberId == barberId && serviceIds.Contains(x.ServiceId) &&
            x.StartUtc > after && x.Status == AppointmentStatus.Scheduled, ct);

    public Task<List<Shift>> ListShiftsAsync(Guid shopId, CancellationToken ct) => db.ForShop<Shift>(shopId).ToListAsync(ct);

    public async Task ReplaceShiftsAsync(Guid shopId, Guid? barberId, Shift[] shifts, CancellationToken ct)
    {
        db.RemoveRange(await db.ForShop<Shift>(shopId).Where(x => x.BarberId == barberId).ToListAsync(ct));
        db.AddRange(shifts);
    }

    public Task<List<Block>> ListActiveBlocksAsync(Guid shopId, DateTime now, CancellationToken ct) =>
        db.ForShop<Block>(shopId).Where(x => x.EndUtc > now).ToListAsync(ct);

    public Task<Block?> FindBlockAsync(Guid shopId, Guid id, CancellationToken ct) =>
        db.ForShop<Block>(shopId).SingleOrDefaultAsync(x => x.Id == id, ct);

    public void Add(Appointment appointment) => db.Add(appointment);
    public void Add(AppointmentEvent activity) => db.Add(activity);
    public void Add(Block block) => db.Add(block);
    public void Remove(Block block) => db.Remove(block);
}
