using System.Net.Mail;
using System.Text.RegularExpressions;
using Cadeira.Business.Exceptions;
using Cadeira.Business.Resources;
using FluentValidation;
using FluentValidation.Results;

namespace Cadeira.Business.Validations;

internal static partial class ViewModelValidation
{
    public static void ValidateInput<T>(this IValidator<T> validator, T input) =>
        validator.Validate(input).EnsureValid();

    public static void EnsureValid(this ValidationResult result)
    {
        if (!result.IsValid)
        {
            var firstError = result.Errors[0];
            throw new RuleException(firstError.ErrorCode, firstError.ErrorMessage);
        }
    }

    public static IRuleBuilderOptions<T, string?> RequiredText<T>(this IRuleBuilder<T, string?> rule, int max) =>
        rule.Must(value => IsRequiredText(value, max))
            .WithErrorCode("invalid_input")
            .WithMessage(_ => ValidationMessages.RequiredText(max));

    public static bool IsRequiredText(string? value, int max) =>
        !string.IsNullOrWhiteSpace(value) && value.Trim().Length <= max;

    public static IRuleBuilderOptions<T, string?> ValidEmail<T>(this IRuleBuilderInitial<T, string?> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .RequiredText(254)
            .Must(IsEmail)
            .WithErrorCode("invalid_email")
            .WithMessage(_ => ValidationMessages.InvalidEmail);

    public static IRuleBuilderOptions<T, string?> ValidPassword<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(value => value is { Length: >= 10 and <= 128 })
            .WithErrorCode("invalid_password")
            .WithMessage(_ => ValidationMessages.InvalidPassword);

    public static IRuleBuilderOptions<T, string?> ValidSlug<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Must(value => value is { Length: >= 3 and <= 80 } && SlugPattern().IsMatch(value))
            .WithErrorCode("invalid_slug")
            .WithMessage(_ => ValidationMessages.InvalidSlug);

    private static bool IsEmail(string? value)
    {
        if (value is null) return false;

        var email = value.Trim().ToLowerInvariant();
        return MailAddress.TryCreate(email, out var address) && address.Address == email;
    }

    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$")]
    private static partial Regex SlugPattern();
}
