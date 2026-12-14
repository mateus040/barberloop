using Cadeira.Business.Exceptions;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.Resources;
using Cadeira.Business.Security;
using Cadeira.Business.Validations;
using Cadeira.Business.ViewModels.Catalog;
using Cadeira.Business.ViewModels.Schedule;
using Cadeira.Business.ViewModels.Team;
using Cadeira.Data.Interfaces;
using Cadeira.Domain;
using FluentValidation;

namespace Cadeira.Business.Services;

public sealed class CatalogService(
    StaffAccess access,
    ICatalogRepository catalog,
    IAgendaRepository agenda,
    IValidator<SaveServiceViewModel> validator) : ICatalogService
{
    public async Task<PanelCatalogViewModel> GetCatalogAsync(StaffIdentity staff, CancellationToken ct)
    {
        var member = await access.GetAsync(staff, ct);
        var shopId = member.ShopId;
        var barbers = await catalog.ListBarbersAsync(shopId, false, ct);
        var services = await catalog.ListServicesAsync(shopId, false, ct);
        var qualifications = await catalog.ListQualificationsAsync(shopId, null, ct);
        var schedules = await agenda.ListShiftsAsync(shopId, ct);
        var blocks = await agenda.ListActiveBlocksAsync(shopId, DateTime.UtcNow, ct);

        return new(
            barbers.Select(BarberViewModel.From).ToArray(),
            services.Select(ServiceViewModel.From).ToArray(),
            qualifications.Select(QualificationViewModel.From).ToArray(),
            schedules.Select(ShiftViewModel.From).ToArray(),
            blocks.Select(BlockViewModel.From).ToArray());
    }

    public Task<ServiceViewModel> AddServiceAsync(StaffIdentity staff, SaveServiceViewModel input, CancellationToken ct) =>
        access.WriteAsync(staff, member =>
        {
            StaffAccess.RequireOwner(member);
            validator.ValidateInput(input);

            var service = new Service { ShopId = member.ShopId, Name = input.Name.Trim() };
            ApplyServiceDetails(service, input);
            catalog.Add(service);
            return Task.FromResult(ServiceViewModel.From(service));
        }, ct);

    public Task<ServiceViewModel> UpdateServiceAsync(
        StaffIdentity staff, Guid id, SaveServiceViewModel input, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            StaffAccess.RequireOwner(member);
            var service = await catalog.FindServiceAsync(member.ShopId, id, false, ct)
                ?? throw RuleException.NotFound();

            validator.ValidateInput(input);
            service.Name = input.Name.Trim();
            ApplyServiceDetails(service, input);

            return ServiceViewModel.From(service);
        }, ct);

    public Task QualifyAsync(StaffIdentity staff, Guid barberId, Guid[] services, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            StaffAccess.RequireOwner(member);

            var shopId = member.ShopId;
            _ = await catalog.FindBarberAsync(shopId, barberId, ct) ?? throw RuleException.NotFound();

            var ids = services.Distinct().ToArray();
            if (await catalog.CountServicesAsync(shopId, ids, ct) != ids.Length)
                throw RuleException.NotFound();

            var existing = await catalog.ListQualificationsAsync(shopId, barberId, ct);
            var removed = existing.Where(x => !ids.Contains(x.ServiceId)).ToArray();
            var removedIds = removed.Select(x => x.ServiceId).ToArray();
            if (await agenda.HasScheduledServicesAsync(shopId, barberId, removedIds, DateTime.UtcNow, ct))
                throw RuleException.Conflict(ApiMessages.RemoveQualificationWithAppointments);

            var added = ids.Except(existing.Select(x => x.ServiceId))
                .Select(id => new Qualification { ShopId = shopId, BarberId = barberId, ServiceId = id });

            catalog.UpdateQualifications(removed, added);
        }, ct);

    private static void ApplyServiceDetails(Service service, SaveServiceViewModel input)
    {
        service.Minutes = input.Minutes;
        service.BufferMinutes = input.BufferMinutes;
        service.Price = input.Price;
        service.Public = input.Public;
    }
}
