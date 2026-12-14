using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.Validations;
using Cadeira.Business.ViewModels;
using Cadeira.Data.Interfaces;
using Cadeira.Domain;

namespace Cadeira.Business.Services;

public sealed class CatalogService(StaffAccess access, IShopRepository shops, ICatalogRepository catalog,
    IAgendaRepository agenda, IMemberPassword passwords) : ICatalogService
{
    public async Task<PanelShop> GetShopAsync(StaffIdentity staff, CancellationToken ct)
    {
        var member = await access.GetAsync(staff, ct);
        return new(await shops.GetAsync(member.ShopId, ct), member.Role, member.BarberId);
    }

    public Task<Shop> UpdateShopAsync(StaffIdentity staff, ShopEdit input, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            Guard.Owner(member);
            var shop = await shops.GetAsync(member.ShopId, ct);
            if (input.Published && !shop.Published)
                await CheckCanPublishAsync(shop, ct);

            shop.Name = Guard.Required(input.Name, 100);
            shop.Address = Guard.Required(input.Address, 250);
            shop.Published = input.Published;
            shop.Paused = input.Paused;
            return shop;
        }, ct);

    private async Task CheckCanPublishAsync(Shop shop, CancellationToken ct)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(shop.TimeZone);
        var now = DateTime.UtcNow;
        var date = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(now, zone));
        var calendar = await agenda.ReadCalendarAsync(shop.Id, now, now.AddDays(31), ct);
        foreach (var service in await catalog.ListServicesAsync(shop.Id, true, ct))
        {
            var ids = await catalog.ListEligibleBarbersAsync(shop.Id, service.Id, null, ct);
            if (ids.Count != 0 && Enumerable.Range(0, 30).Any(i =>
                Rules.Slots(shop, calendar, ids, date.AddDays(i), service.Minutes + service.BufferMinutes, now).Count > 0))
                return;
        }
        throw Guard.Conflict("Cadastre um serviço público, um profissional habilitado e pelo menos um horário livre.");
    }

    public async Task<PanelCatalog> GetCatalogAsync(StaffIdentity staff, CancellationToken ct)
    {
        var member = await access.GetAsync(staff, ct);
        var shopId = member.ShopId;
        return new(await catalog.ListBarbersAsync(shopId, false, ct), await catalog.ListServicesAsync(shopId, false, ct),
            await catalog.ListQualificationsAsync(shopId, null, ct), await agenda.ListShiftsAsync(shopId, ct),
            await agenda.ListActiveBlocksAsync(shopId, DateTime.UtcNow, ct));
    }

    public Task<Barber> AddBarberAsync(StaffIdentity staff, BarberInput input, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            Guard.Owner(member);
            await CheckBarberLimitAsync(member.ShopId, ct);
            var barber = new Barber { ShopId = member.ShopId, Name = Guard.Required(input.Name, 100) };
            catalog.Add(barber);
            return barber;
        }, ct);

    public Task<Barber> UpdateBarberAsync(StaffIdentity staff, Guid id, BarberEdit input, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            Guard.Owner(member);
            var barber = await FindBarberAsync(member.ShopId, id, ct);
            if (input.Active && !barber.Active) await CheckBarberLimitAsync(member.ShopId, ct);
            if (!input.Active && barber.Active)
            {
                var affected = await agenda.ListUpcomingAsync(member.ShopId, DateTime.UtcNow, id, ct);
                if (affected.Count != 0)
                    throw new ScheduleConflictException("Resolva as reservas futuras antes de desativar o profissional.", affected.Select(x => x.Id).ToArray());
            }

            barber.Active = input.Active;
            barber.Name = Guard.Required(input.Name, 100);
            return barber;
        }, ct);

    private async Task CheckBarberLimitAsync(Guid shopId, CancellationToken ct)
    {
        var limit = Rules.BarberLimit(await shops.FindSubscriptionAsync(shopId, ct));
        if (await catalog.CountActiveBarbersAsync(shopId, ct) >= limit)
            throw Guard.Conflict($"O plano permite até {limit} profissionais ativos.");
    }

    public Task<MemberView> AddMemberAsync(StaffIdentity staff, MemberInput input, CancellationToken ct) =>
        access.WriteAsync(staff, async owner =>
        {
            Guard.Owner(owner);
            var email = Guard.Credentials(input.Email, input.Password);
            if (input.Role is not ("Barber" or "Reception")) throw new RuleException("invalid_role", "Selecione Barber ou Reception.");
            if (input.Role == "Barber")
                await FindBarberAsync(owner.ShopId, input.BarberId ?? throw Guard.Missing(), ct);
            else if (input.BarberId is not null)
                throw new RuleException("invalid_barber", "A recepção não tem agenda própria.");
            var plan = await shops.FindSubscriptionAsync(owner.ShopId, ct);
            if (input.Role == "Reception" && plan?.Plan == Plan.Solo)
                throw Guard.Conflict("A recepção está disponível no plano Equipe.");

            var member = new Member { ShopId = owner.ShopId, Email = email, Role = input.Role, BarberId = input.BarberId, PasswordHash = "" };
            member.PasswordHash = passwords.Hash(member, input.Password);
            shops.Add(member);
            return new MemberView(member.Id, member.Email, member.Role, member.BarberId);
        }, ct);

    public Task RemoveMemberAsync(StaffIdentity staff, Guid id, CancellationToken ct) =>
        access.WriteAsync(staff, async owner =>
        {
            Guard.Owner(owner);
            var member = await shops.FindMemberAsync(owner.ShopId, id, ct);
            if (member is null || member.Role == "Owner") throw Guard.Missing();
            shops.Remove(member);
        }, ct);

    public Task<Service> AddServiceAsync(StaffIdentity staff, ServiceInput input, CancellationToken ct) =>
        access.WriteAsync(staff, member =>
        {
            Guard.Owner(member);
            var service = new Service { ShopId = member.ShopId, Name = "" };
            ApplyService(service, input);
            catalog.Add(service);
            return Task.FromResult(service);
        }, ct);

    public Task<Service> UpdateServiceAsync(StaffIdentity staff, Guid id, ServiceInput input, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            Guard.Owner(member);
            var service = await catalog.FindServiceAsync(member.ShopId, id, false, ct) ?? throw Guard.Missing();
            ApplyService(service, input);
            return service;
        }, ct);

    private static void ApplyService(Service service, ServiceInput input)
    {
        if (input.Minutes is < 5 or > 360 || input.BufferMinutes is < 0 or > 120 ||
            input.Price is < 0 or > 9999999999.99m || decimal.Round(input.Price, 2) != input.Price)
            throw new RuleException("invalid_service", "Confira duração, intervalo e preço.");
        service.Name = Guard.Required(input.Name, 100);
        service.Minutes = input.Minutes;
        service.BufferMinutes = input.BufferMinutes;
        service.Price = input.Price;
        service.Public = input.Public;
    }

    public Task QualifyAsync(StaffIdentity staff, Guid barberId, Guid[] services, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            Guard.Owner(member);
            var shopId = member.ShopId;
            await FindBarberAsync(shopId, barberId, ct);
            var ids = services.Distinct().ToArray();
            if (await catalog.CountServicesAsync(shopId, ids, ct) != ids.Length) throw Guard.Missing();
            var existing = await catalog.ListQualificationsAsync(shopId, barberId, ct);
            var removed = existing.Where(x => !ids.Contains(x.ServiceId)).ToArray();
            if (await agenda.HasScheduledServicesAsync(shopId, barberId, removed.Select(x => x.ServiceId).ToArray(), DateTime.UtcNow, ct))
                throw Guard.Conflict("Resolva as reservas futuras dos serviços removidos.");
            var added = ids.Except(existing.Select(x => x.ServiceId))
                .Select(id => new Qualification { ShopId = shopId, BarberId = barberId, ServiceId = id });
            catalog.UpdateQualifications(removed, added);
        }, ct);

    public Task SetScheduleAsync(StaffIdentity staff, ShiftInput input, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            Guard.Owner(member);
            var shopId = member.ShopId;
            if (input.BarberId is Guid id) await FindBarberAsync(shopId, id, ct);
            if (input.Periods is null || input.Periods.Length > 35)
                throw new RuleException("invalid_schedule", "Informe até 35 períodos semanais.");
            var shifts = input.Periods.Select(x => new Shift { Day = x.Day, Start = x.Start, End = x.End, ShopId = shopId, BarberId = input.BarberId }).ToArray();
            foreach (var day in shifts.GroupBy(x => x.Day))
            {
                var ordered = day.OrderBy(x => x.Start).ToArray();
                if (!Enum.IsDefined(day.Key) || ordered.Where((x, i) => x.End <= x.Start || (i > 0 && ordered[i - 1].End > x.Start)).Any())
                    throw new RuleException("invalid_schedule", "Use períodos no mesmo dia, sem sobreposição e com fim após o início.");
            }

            var now = DateTime.UtcNow;
            var shop = await shops.GetAsync(shopId, ct);
            var zone = TimeZoneInfo.FindSystemTimeZoneById(shop.TimeZone);
            var upcoming = await agenda.ListUpcomingAsync(shopId, now, input.BarberId, ct);
            var affected = upcoming.Where(a =>
            {
                var start = TimeZoneInfo.ConvertTimeFromUtc(a.StartUtc, zone);
                var end = TimeZoneInfo.ConvertTimeFromUtc(a.EndUtc, zone);
                return !shifts.Any(x => x.Day == start.DayOfWeek && x.Start <= TimeOnly.FromDateTime(start) && x.End >= TimeOnly.FromDateTime(end));
            }).Select(a => a.Id).ToArray();
            if (affected.Length > 0)
                throw new ScheduleConflictException("Resolva os agendamentos afetados antes de mudar a jornada.", affected);
            await agenda.ReplaceShiftsAsync(shopId, input.BarberId, shifts, ct);
        }, ct);

    public Task<Block> AddBlockAsync(StaffIdentity staff, BlockInput input, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            Guard.Operations(member);
            if (input.BarberId is Guid id) await FindBarberAsync(member.ShopId, id, ct);
            var start = input.Start.UtcDateTime;
            var end = input.End.UtcDateTime;
            Guard.BookingDate(start);
            if (end <= start || end > start.AddDays(90)) throw new RuleException("invalid_block", "Informe um período de até 90 dias.");
            var affected = await agenda.FindOverlappingIdsAsync(member.ShopId, start, end, input.BarberId, ct);
            if (affected.Length > 0)
                throw new ScheduleConflictException("Resolva os agendamentos afetados antes de bloquear.", affected);
            var block = new Block { ShopId = member.ShopId, BarberId = input.BarberId, StartUtc = start, EndUtc = end, Reason = Guard.Required(input.Reason, 200) };
            agenda.Add(block);
            return block;
        }, ct);

    public Task RemoveBlockAsync(StaffIdentity staff, Guid id, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            Guard.Operations(member);
            agenda.Remove(await agenda.FindBlockAsync(member.ShopId, id, ct) ?? throw Guard.Missing());
        }, ct);

    private async Task<Barber> FindBarberAsync(Guid shopId, Guid id, CancellationToken ct) =>
        await catalog.FindBarberAsync(shopId, id, ct) ?? throw Guard.Missing();
}
