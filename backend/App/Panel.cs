using System.Globalization;
using System.Text;
using Cadeira.Business;
using Cadeira.Data;
using Cadeira.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

static class Panel
{
    public static async Task<IResult> GetShop(HttpContext ctx, ShopDb db, CancellationToken ct)
    {
        var m = await Guard.Member(db, ctx.User, ct);
        return Results.Ok(new { shop = await db.Shops.SingleAsync(s => s.Id == m.ShopId, ct), m.Role, m.BarberId });
    }

    public static Task<IResult> UpdateShop(ShopEdit input, HttpContext ctx, ShopDb db, CancellationToken ct) =>
        Write(ctx, db, ct, async m =>
        {
            Guard.Owner(m);
            var s = await db.Shops.SingleAsync(x => x.Id == m.ShopId, ct);
            if (input.Published && !s.Published)
            {
                var zone = TimeZoneInfo.FindSystemTimeZoneById(s.TimeZone);
                var now = DateTime.UtcNow;
                var date = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(now, zone));
                var calendar = await Bookings.Calendar(db, s.Id, now, now.AddDays(31), ct);
                var services = await db.ForShop<Service>(s.Id).Where(x => x.Public).ToListAsync(ct);
                var found = false;
                foreach (var service in services)
                {
                    var ids = await Bookings.Eligible(db, s.Id, service.Id, null).ToListAsync(ct);
                    if (ids.Count == 0) continue;
                    found = Enumerable.Range(0, 30).Any(i => Rules.Slots(s, calendar, ids, date.AddDays(i), service.Minutes + service.BufferMinutes, now).Count > 0);
                    if (found) break;
                }
                if (!found) throw Guard.Conflict("Cadastre um serviço público, um profissional habilitado e pelo menos um horário livre.");
            }
            s.Name = Guard.Required(input.Name, 100);
            s.Address = Guard.Required(input.Address, 250);
            s.Published = input.Published;
            s.Paused = input.Paused;
            return Results.Ok(s);
        });

    public static async Task<IResult> Catalog(HttpContext ctx, ShopDb db, CancellationToken ct)
    {
        var m = await Guard.Member(db, ctx.User, ct);
        return Results.Ok(new {
            barbers = await db.ForShop<Barber>(m.ShopId).ToListAsync(ct),
            services = await db.ForShop<Service>(m.ShopId).ToListAsync(ct),
            qualifications = await db.ForShop<Qualification>(m.ShopId).ToListAsync(ct),
            schedules = await db.ForShop<Shift>(m.ShopId).ToListAsync(ct),
            blocks = await db.ForShop<Block>(m.ShopId).Where(x => x.EndUtc > DateTime.UtcNow).ToListAsync(ct)
        });
    }

    public static Task<IResult> AddBarber(BarberInput input, HttpContext ctx, ShopDb db, CancellationToken ct) =>
        Write(ctx, db, ct, async m =>
        {
            Guard.Owner(m);
            var limit = Rules.BarberLimit(await Guard.Subscription(db, m.ShopId, ct));
            if (await db.ForShop<Barber>(m.ShopId).CountAsync(x => x.Active, ct) >= limit)
                throw Guard.Conflict($"O plano permite até {limit} profissionais ativos.");
            var b = new Barber { ShopId = m.ShopId, Name = Guard.Required(input.Name, 100) };
            db.Add(b);
            return Results.Ok(b);
        });

    public static Task<IResult> AddMember(MemberInput input, IPasswordHasher<Member> hasher, HttpContext ctx, ShopDb db, CancellationToken ct) =>
        Write(ctx, db, ct, async m =>
        {
            Guard.Owner(m);
            Guard.Credentials(input.Email, input.Password);
            if (input.Role is not ("Barber" or "Reception")) throw new RuleException("invalid_role", "Selecione Barber ou Reception.");
            if (input.Role == "Barber")
                await Guard.Barber(db, m.ShopId, input.BarberId ?? throw Guard.Missing(), ct);
            else if (input.BarberId is not null)
                throw new RuleException("invalid_barber", "A recepção não tem agenda própria.");
            var plan = await Guard.Subscription(db, m.ShopId, ct);
            if (input.Role == "Reception" && plan?.Plan == Plan.Solo)
                throw Guard.Conflict("A recepção está disponível no plano Equipe.");
            var member = new Member { ShopId = m.ShopId, Email = Guard.Email(input.Email), Role = input.Role, BarberId = input.BarberId, PasswordHash = "" };
            member.PasswordHash = hasher.HashPassword(member, input.Password);
            db.Add(member);
            return Results.Ok(new { member.Id, member.Email, member.Role, member.BarberId });
        });

    public static Task<IResult> RemoveMember(Guid id, HttpContext ctx, ShopDb db, CancellationToken ct) =>
        Write(ctx, db, ct, async m =>
        {
            Guard.Owner(m);
            var member = await db.ForShop<Member>(m.ShopId).SingleOrDefaultAsync(x => x.Id == id && x.Role != "Owner", ct)
                ?? throw Guard.Missing();
            db.Remove(member);
            return Results.NoContent();
        });

    public static Task<IResult> UpdateBarber(Guid id, BarberEdit input, HttpContext ctx, ShopDb db, CancellationToken ct) =>
        Write(ctx, db, ct, async m =>
        {
            Guard.Owner(m);
            var barber = await Guard.Barber(db, m.ShopId, id, ct);
            if (input.Active && !barber.Active)
            {
                var limit = Rules.BarberLimit(await Guard.Subscription(db, m.ShopId, ct));
                if (await db.ForShop<Barber>(m.ShopId).CountAsync(x => x.Active, ct) >= limit)
                    throw Guard.Conflict($"O plano permite até {limit} profissionais ativos.");
            }
            if (!input.Active && barber.Active)
            {
                var affected = await db.ForShop<Appointment>(m.ShopId).Where(a => a.BarberId == id && a.EndUtc > DateTime.UtcNow &&
                    (a.Status == AppointmentStatus.Scheduled || a.Status == AppointmentStatus.InProgress)).Select(a => a.Id).ToArrayAsync(ct);
                if (affected.Length != 0)
                    return Results.Conflict(new { message = "Resolva as reservas futuras antes de desativar o profissional.", affected });
            }
            barber.Active = input.Active;
            barber.Name = Guard.Required(input.Name, 100);
            return Results.Ok(barber);
        });

    public static Task<IResult> AddService(ServiceInput input, HttpContext ctx, ShopDb db, CancellationToken ct) =>
        Write(ctx, db, ct, m =>
        {
            Guard.Owner(m);
            var s = new Service { ShopId = m.ShopId, Name = "" };
            ApplyService(s, input);
            db.Add(s);
            return Task.FromResult(Results.Ok(s));
        });

    public static Task<IResult> UpdateService(Guid id, ServiceInput input, HttpContext ctx, ShopDb db, CancellationToken ct) =>
        Write(ctx, db, ct, async m =>
        {
            Guard.Owner(m);
            var service = await db.ForShop<Service>(m.ShopId).SingleOrDefaultAsync(x => x.Id == id, ct) ?? throw Guard.Missing();
            ApplyService(service, input);
            return Results.Ok(service);
        });

    private static void ApplyService(Service s, ServiceInput input)
    {
        if (input.Minutes is < 5 or > 360 || input.BufferMinutes is < 0 or > 120 ||
            input.Price is < 0 or > 9999999999.99m || decimal.Round(input.Price, 2) != input.Price)
            throw new RuleException("invalid_service", "Confira duração, intervalo e preço.");
        s.Name = Guard.Required(input.Name, 100);
        s.Minutes = input.Minutes;
        s.BufferMinutes = input.BufferMinutes;
        s.Price = input.Price;
        s.Public = input.Public;
    }

    public static Task<IResult> Qualify(Guid id, Guid[] services, HttpContext ctx, ShopDb db, CancellationToken ct) =>
        Write(ctx, db, ct, async m =>
        {
            Guard.Owner(m);
            await Guard.Barber(db, m.ShopId, id, ct);
            var ids = services.Distinct().ToArray();
            if (await db.ForShop<Service>(m.ShopId).CountAsync(x => ids.Contains(x.Id), ct) != ids.Length) throw Guard.Missing();
            var existing = await db.ForShop<Qualification>(m.ShopId).Where(x => x.BarberId == id).ToListAsync(ct);
            var removed = existing.Where(q => !ids.Contains(q.ServiceId)).ToArray();
            var removedIds = removed.Select(x => x.ServiceId).ToArray();
            if (await db.ForShop<Appointment>(m.ShopId).AnyAsync(a => a.BarberId == id && removedIds.Contains(a.ServiceId) &&
                a.StartUtc > DateTime.UtcNow && a.Status == AppointmentStatus.Scheduled, ct))
                throw Guard.Conflict("Resolva as reservas futuras dos serviços removidos.");
            db.RemoveRange(removed);
            db.AddRange(ids.Except(existing.Select(x => x.ServiceId)).Select(s => new Qualification { ShopId = m.ShopId, BarberId = id, ServiceId = s }));
            return Results.NoContent();
        });

    public static Task<IResult> SetSchedule(ShiftInput input, HttpContext ctx, ShopDb db, CancellationToken ct) =>
        Write(ctx, db, ct, async m =>
        {
            Guard.Owner(m);
            if (input.BarberId is Guid id) await Guard.Barber(db, m.ShopId, id, ct);
            if (input.Periods is null || input.Periods.Length > 35)
                throw new RuleException("invalid_schedule", "Informe até 35 períodos semanais.");
            var shifts = input.Periods.Select(x => new Shift { Day = x.Day, Start = x.Start, End = x.End, ShopId = m.ShopId, BarberId = input.BarberId }).ToArray();
            foreach (var day in shifts.GroupBy(x => x.Day))
            {
                var ordered = day.OrderBy(x => x.Start).ToArray();
                if (!Enum.IsDefined(day.Key) || ordered.Where((x, i) => x.End <= x.Start || (i > 0 && ordered[i - 1].End > x.Start)).Any())
                    throw new RuleException("invalid_schedule", "Use períodos no mesmo dia, sem sobreposição e com fim após o início.");
            }
            var now = DateTime.UtcNow;
            var shop = await db.Shops.SingleAsync(x => x.Id == m.ShopId, ct);
            var zone = TimeZoneInfo.FindSystemTimeZoneById(shop.TimeZone);
            var upcoming = await db.ForShop<Appointment>(m.ShopId).Where(a => a.EndUtc > now &&
                (a.Status == AppointmentStatus.Scheduled || a.Status == AppointmentStatus.InProgress) &&
                (input.BarberId == null || a.BarberId == input.BarberId)).ToListAsync(ct);
            var affected = upcoming.Where(a =>
            {
                var start = TimeZoneInfo.ConvertTimeFromUtc(a.StartUtc, zone);
                var end = TimeZoneInfo.ConvertTimeFromUtc(a.EndUtc, zone);
                return !shifts.Any(x => x.Day == start.DayOfWeek && x.Start <= TimeOnly.FromDateTime(start) && x.End >= TimeOnly.FromDateTime(end));
            }).Select(a => a.Id).ToArray();
            if (affected.Length > 0) return Results.Conflict(new { message = "Resolva os agendamentos afetados antes de mudar a jornada.", affected });
            db.RemoveRange(await db.ForShop<Shift>(m.ShopId).Where(x => x.BarberId == input.BarberId).ToListAsync(ct));
            db.AddRange(shifts);
            return Results.NoContent();
        });

    public static Task<IResult> AddBlock(BlockInput input, HttpContext ctx, ShopDb db, CancellationToken ct) =>
        Write(ctx, db, ct, async m =>
        {
            Guard.Operations(m);
            if (input.BarberId is Guid id) await Guard.Barber(db, m.ShopId, id, ct);
            var start = input.Start.UtcDateTime;
            var end = input.End.UtcDateTime;
            Bookings.CheckDate(start);
            if (end <= start || end > start.AddDays(90)) throw new RuleException("invalid_block", "Informe um período de até 90 dias.");
            var affected = await db.ForShop<Appointment>(m.ShopId).Where(a => a.StartUtc < end && a.EndUtc > start &&
                (input.BarberId == null || a.BarberId == input.BarberId) &&
                (a.Status == AppointmentStatus.Scheduled || a.Status == AppointmentStatus.InProgress)).Select(a => a.Id).ToArrayAsync(ct);
            if (affected.Length > 0) return Results.Conflict(new { message = "Resolva os agendamentos afetados antes de bloquear.", affected });
            var block = new Block { ShopId = m.ShopId, BarberId = input.BarberId, StartUtc = start, EndUtc = end, Reason = Guard.Required(input.Reason, 200) };
            db.Add(block);
            return Results.Ok(block);
        });

    public static Task<IResult> RemoveBlock(Guid id, HttpContext ctx, ShopDb db, CancellationToken ct) =>
        Write(ctx, db, ct, async m =>
        {
            Guard.Operations(m);
            db.Remove(await db.ForShop<Block>(m.ShopId).SingleOrDefaultAsync(x => x.Id == id, ct) ?? throw Guard.Missing());
            return Results.NoContent();
        });

    private static IQueryable<Appointment> Range(ShopDb db, Member m, DateTimeOffset from, DateTimeOffset to)
    {
        if (from >= to || to - from > TimeSpan.FromDays(93)) throw new RuleException("invalid_range", "Selecione um intervalo de até 93 dias.");
        return db.ForShop<Appointment>(m.ShopId).Where(x => x.StartUtc >= from.UtcDateTime && x.StartUtc < to.UtcDateTime &&
            (m.Role != "Barber" || x.BarberId == m.BarberId)).OrderBy(x => x.StartUtc);
    }

    public static async Task<IResult> Agenda(DateTimeOffset from, DateTimeOffset to, HttpContext ctx, ShopDb db, CancellationToken ct)
    {
        var m = await Guard.Member(db, ctx.User, ct);
        return Results.Ok((await Range(db, m, from, to).ToListAsync(ct)).Select(a => Bookings.View(a, true)));
    }

    public static async Task<IResult> Export(DateTimeOffset from, DateTimeOffset to, HttpContext ctx, ShopDb db, CancellationToken ct)
    {
        var m = await Guard.Member(db, ctx.User, ct);
        Guard.Owner(m);
        var rows = await Range(db, m, from, to).ToListAsync(ct);
        var csv = new StringBuilder("inicio_utc,cliente,contato,servico,preco,status\r\n");
        foreach (var a in rows) csv.AppendLine(string.Join(",", Cell(a.StartUtc.ToString("O")), Cell(a.CustomerName),
            Cell(a.Contact), Cell(a.ServiceName), Cell(a.Price.ToString(CultureInfo.InvariantCulture)), Cell(a.Status.ToString())));
        ctx.Response.Headers.CacheControl = "no-store";
        return Results.File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv; charset=utf-8", "agenda.csv");
    }

    private static string Cell(string value)
    {
        if ("=+-@\t\r\n".Contains(value.FirstOrDefault())) value = "'" + value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    public static async Task<IResult> Book(Booking input, HttpContext ctx, ShopDb db, CancellationToken ct)
    {
        var m = await Guard.Member(db, ctx.User, ct);
        Guard.Operations(m);
        var a = await Bookings.Create(db, m.ShopId, input, Public.Token(ctx.Request), Public.Key(ctx.Request), m.Id.ToString(), false, ct);
        return Results.Ok(Bookings.View(a, true));
    }

    public static Task<IResult> ChangeStatus(Guid id, StatusInput input, HttpContext ctx, ShopDb db, CancellationToken ct) =>
        Write(ctx, db, ct, async m =>
        {
            var a = await Bookings.Find(db, m.ShopId, id, ct);
            Guard.Scope(m, a.BarberId);
            Rules.Transition(a, input.Status, DateTime.UtcNow);
            var reason = input.Status == AppointmentStatus.Cancelled ? Guard.Required(input.Reason, 200) : null;
            Bookings.Event(db, a, input.Status.ToString(), m.Id.ToString(), reason);
            return Results.Ok(Bookings.View(a, true));
        });

    public static Task<IResult> Reschedule(Guid id, Move input, HttpContext ctx, ShopDb db, CancellationToken ct) =>
        Write(ctx, db, ct, async m =>
        {
            Guard.Operations(m);
            var a = await Bookings.Find(db, m.ShopId, id, ct);
            await Bookings.Move(db, a, input, m.Id.ToString(), false, ct);
            return Results.Ok(Bookings.View(a, true));
        });

    public static async Task<IResult> GetPlan(HttpContext ctx, ShopDb db, CancellationToken ct)
    {
        var m = await Guard.Member(db, ctx.User, ct);
        Guard.Owner(m);
        var shop = await db.Shops.SingleAsync(s => s.Id == m.ShopId, ct);
        var sub = await Guard.Subscription(db, m.ShopId, ct);
        return Results.Ok(new { shop.TrialEndsUtc, subscription = sub, acceptsBookings = Rules.CanBook(shop, sub, DateTime.UtcNow),
            barberLimit = Rules.BarberLimit(sub) });
    }

    public static Task<IResult> CancelPlan(HttpContext ctx, ShopDb db, CancellationToken ct) =>
        Write(ctx, db, ct, async m =>
        {
            Guard.Owner(m);
            var sub = await Guard.Subscription(db, m.ShopId, ct) ?? throw Guard.Missing();
            sub.StopAtPeriodEnd = true;
            return Results.Ok(new { endsAt = DateTime.SpecifyKind(sub.PaidThroughUtc, DateTimeKind.Utc) });
        });

    public static Task<IResult> SimulatePlan(PlanInput input, HttpContext ctx, ShopDb db, CancellationToken ct) =>
        Write(ctx, db, ct, async m =>
        {
            Guard.Owner(m);
            if (!Enum.IsDefined(input.Plan)) throw new RuleException("invalid_plan", "Selecione Solo ou Team.");
            if (input.Plan == Plan.Solo)
            {
                if (await db.ForShop<Barber>(m.ShopId).CountAsync(x => x.Active, ct) > 1)
                    throw Guard.Conflict("Mantenha apenas um profissional ativo antes de simular o plano Solo.");
                if (await db.ForShop<Member>(m.ShopId).AnyAsync(x => x.Role == "Reception", ct))
                    throw Guard.Conflict("Remova os acessos de recepção antes de simular o plano Solo.");
            }
            var sub = await Guard.Subscription(db, m.ShopId, ct);
            if (sub is null)
            {
                sub = new Subscription { ShopId = m.ShopId };
                db.Add(sub);
            }
            sub.Plan = input.Plan;
            sub.PaidThroughUtc = DateTime.UtcNow.AddDays(30);
            sub.StopAtPeriodEnd = false;
            return Results.Ok(sub);
        });

    private static async Task<IResult> Write(HttpContext ctx, ShopDb db, CancellationToken ct, Func<Member, Task<IResult>> run)
    {
        var m = await Guard.Member(db, ctx.User, ct);
        await using var tx = await db.LockShop(m.ShopId, ct);
        var result = await run(m);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return result;
    }
}
