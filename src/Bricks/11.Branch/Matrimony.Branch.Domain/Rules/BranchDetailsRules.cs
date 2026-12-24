using Matrimony.Branch.Domain.Enums;
using Matrimony.SharedKernel.Extensions;
using System.Text.RegularExpressions;

namespace Matrimony.Branch.Domain.Rules;

public static partial class BranchDetailsRules
{
    public const string DefaultTimeZone = "Asia/Kolkata";

    public static string RequireCode(string? code) =>
        code.TrimToNull()?.ToUpperInvariant() is { } value && CodePattern().IsMatch(value) ? value : throw BranchErrors.Invalid("code_invalid", "Use 2 to 10 letters or digits for the branch code.");

    public static BranchKind RequireKind(string? kind) =>
        Enum.TryParse<BranchKind>(kind, true, out var value) && Enum.IsDefined(value) ? value : throw BranchErrors.Invalid("kind_unknown", "Choose the kind of branch.");

    public static string RequirePhone(string? phone) =>
        phone.TrimToNull() is { } value && PhonePattern().IsMatch(value) ? value : throw BranchErrors.Invalid("phone_invalid", "Enter a phone number with 8 to 15 digits.");

    public static string? ReadEmail(string? email) =>
        email.TrimToNull() is not { } value ? null : value.Length <= 200 && EmailPattern().IsMatch(value) ? value : throw BranchErrors.Invalid("email_invalid", "Enter a valid email address.");

    public static string RequireTimeZone(string? timeZoneId) =>
        TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId.TrimToNull() ?? DefaultTimeZone, out var zone) ? zone.Id : throw BranchErrors.Invalid("time_zone_unknown", "Choose a known time zone, for example Asia/Kolkata.");

    [GeneratedRegex("^[A-Z0-9]{2,10}$")]
    private static partial Regex CodePattern();

    [GeneratedRegex("^\\+?[0-9][0-9 -]{6,17}[0-9]$")]
    private static partial Regex PhonePattern();

    [GeneratedRegex("^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$")]
    private static partial Regex EmailPattern();
}
