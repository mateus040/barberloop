using System.Net.Mail;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Cadeira.Business;
using Cadeira.Data;
using Cadeira.Domain;
using Microsoft.EntityFrameworkCore;

record Register(string Name, string Slug, string Address, string Email, string Password);
record Login(string Slug, string Email, string Password);
record ShopEdit(string Name, string Address, bool Published, bool Paused);
record BarberInput(string Name);
record BarberEdit(string Name, bool Active);
record PlanInput(Plan Plan);
record MemberInput(string Email, string Password, string Role, Guid? BarberId);
record ServiceInput(string Name, int Minutes, decimal Price, int BufferMinutes, bool Public = true);
record ShiftInput(Guid? BarberId, ShiftPeriod[] Periods);
record ShiftPeriod(DayOfWeek Day, TimeOnly Start, TimeOnly End);
record BlockInput(Guid? BarberId, DateTimeOffset Start, DateTimeOffset End, string Reason);
record Booking(Guid ServiceId, Guid? BarberId, DateTimeOffset Start, string CustomerName, string Contact);
record Move(Guid BarberId, DateTimeOffset Start);
record StatusInput(AppointmentStatus Status, string? Reason);

static partial class Guard
{
    public static string Required(string? value, int max) =>
        string.IsNullOrWhiteSpace(value) || value.Trim().Length > max
            ? throw new RuleException("invalid_input", $"Informe um valor com até {max} caracteres.") : value.Trim();
    public static string Email(string? value)
    {
        var email = Required(value, 254).ToLowerInvariant();
        return MailAddress.TryCreate(email, out var address) && address.Address == email
            ? email : throw new RuleException("invalid_email", "Informe um e-mail válido.");
    }
    public static void Credentials(string email, string password)
    {
        Email(email);
        if (password is null || password.Length is < 10 or > 128)
            throw new RuleException("invalid_password", "Use uma senha de 10 a 128 caracteres.");
    }
    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$")]
    private static partial Regex SlugPattern();
    public static void Slug(string? value)
    {
        if (value is null || value.Length is < 3 or > 80 || !SlugPattern().IsMatch(value))
            throw new RuleException("invalid_slug", "Use 3 a 80 caracteres com letras minúsculas, números e hífens.");
    }
    public static RuleException Missing() => new("not_found", "Registro não encontrado.", 404);
    public static RuleException Forbidden() => new("forbidden", "Seu perfil não permite esta ação.", 403);
    public static RuleException Conflict(string message) => new("conflict", message, 409);
    public static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    public static void Owner(Member m) { if (m.Role != "Owner") throw Forbidden(); }
    public static void Operations(Member m) { if (m.Role == "Barber") throw Forbidden(); }
    public static void Scope(Member m, Guid barber) { if (m.Role == "Barber" && m.BarberId != barber) throw Missing(); }

    public static async Task<Shop> ShopBySlug(ShopDb db, string slug, bool published, CancellationToken ct) =>
        await db.Shops.SingleOrDefaultAsync(x => x.Slug == slug && (!published || x.Published), ct) ?? throw Missing();

    public static async Task<Member> Member(ShopDb db, ClaimsPrincipal user, CancellationToken ct)
    {
        if (!Guid.TryParse(user.FindFirstValue("shop"), out var shop) ||
            !Guid.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id)) throw Forbidden();
        return await db.ForShop<Member>(shop).SingleOrDefaultAsync(x => x.Id == id, ct) ?? throw Forbidden();
    }

    public static async Task<Barber> Barber(ShopDb db, Guid shop, Guid id, CancellationToken ct) =>
        await db.ForShop<Barber>(shop).SingleOrDefaultAsync(x => x.Id == id, ct) ?? throw Missing();
    public static async Task<Subscription?> Subscription(ShopDb db, Guid shop, CancellationToken ct) =>
        await db.ForShop<Subscription>(shop).SingleOrDefaultAsync(ct);
}
