using System.Globalization;
using System.Resources;

namespace Cadeira.Business.Resources;

public static class ValidationMessages
{
    private static readonly ResourceManager Resources = new(typeof(ValidationMessages));

    public static string RequiredText(int max) =>
        string.Format(CultureInfo.CurrentCulture, Get(nameof(RequiredText)), max);

    public static string InvalidEmail => Get(nameof(InvalidEmail));
    public static string InvalidPassword => Get(nameof(InvalidPassword));
    public static string InvalidSlug => Get(nameof(InvalidSlug));
    public static string InvalidDate => Get(nameof(InvalidDate));
    public static string InvalidService => Get(nameof(InvalidService));
    public static string InvalidRole => Get(nameof(InvalidRole));
    public static string ReceptionWithBarber => Get(nameof(ReceptionWithBarber));
    public static string InvalidScheduleCount => Get(nameof(InvalidScheduleCount));
    public static string InvalidSchedulePeriods => Get(nameof(InvalidSchedulePeriods));
    public static string InvalidBlock => Get(nameof(InvalidBlock));
    public static string InvalidPlan => Get(nameof(InvalidPlan));
    public static string InvalidRange => Get(nameof(InvalidRange));

    private static string Get(string key) =>
        Resources.GetString(key) ?? throw new MissingManifestResourceException(key);
}
