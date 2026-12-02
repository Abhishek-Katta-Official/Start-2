using System.Globalization;
using Matrimony.Profile.Domain.Rules;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public static class ProfileFieldFormatter
{
    public static string? Format(object? value) =>
        !ProfileFieldValues.IsFilled(value) && value is not 0 ? null
        : value switch
        {
            bool flag => flag ? "Yes" : "No",
            DateOnly date => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            TimeOnly time => time.ToString("HH:mm", CultureInfo.InvariantCulture),
            decimal amount => amount.ToString("N0", CultureInfo.InvariantCulture),
            Enum choice => Humanize(choice.ToString()),
            _ => Convert.ToString(value, CultureInfo.InvariantCulture),
        };

    private static string Humanize(string value) =>
        string.Concat(value.Select((character, index) => index > 0 && char.IsUpper(character) ? $" {char.ToLowerInvariant(character)}" : character.ToString()));
}
