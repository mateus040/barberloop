using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Cadeira.Domain;

namespace Cadeira.Business.Validations;

internal static partial class Guard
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

    public static string Credentials(string email, string password)
    {
        var normalizedEmail = Email(email);
        if (password is null || password.Length is < 10 or > 128)
            throw new RuleException("invalid_password", "Use uma senha de 10 a 128 caracteres.");
        return normalizedEmail;
    }

    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$")]
    private static partial Regex SlugPattern();

    public static void Slug(string? value)
    {
        if (value is null || value.Length is < 3 or > 80 || !SlugPattern().IsMatch(value))
            throw new RuleException("invalid_slug", "Use 3 a 80 caracteres com letras minúsculas, números e hífens.");
    }

    public static void BookingDate(DateTime start)
    {
        if (start < DateTime.UtcNow.AddDays(-1) || start > DateTime.UtcNow.AddYears(1))
            throw new RuleException("invalid_date", "Selecione uma data dentro do próximo ano.");
    }

    public static void BookingToken(string token)
    {
        if (token.Length != 64 || !token.All(Uri.IsHexDigit)) throw Missing();
    }

    public static RuleException Missing() => new("not_found", "Registro não encontrado.", 404);
    public static RuleException Forbidden() => new("forbidden", "Seu perfil não permite esta ação.", 403);
    public static RuleException Conflict(string message) => new("conflict", message, 409);
    public static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    public static void Owner(Member member) { if (member.Role != "Owner") throw Forbidden(); }
    public static void Operations(Member member) { if (member.Role == "Barber") throw Forbidden(); }
    public static void Scope(Member member, Guid barberId) { if (member.Role == "Barber" && member.BarberId != barberId) throw Missing(); }
}
