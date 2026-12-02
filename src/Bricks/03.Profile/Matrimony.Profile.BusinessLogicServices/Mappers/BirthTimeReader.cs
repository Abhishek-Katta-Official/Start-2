using System.Globalization;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class BirthTimeReader
{
    public static TimeOnly? Read(string? value) =>
        value.TrimToNull() is not { } text ? null
        : TimeOnly.TryParse(text, CultureInfo.InvariantCulture, out var time) ? time
        : throw ProfileErrors.InvalidField("horoscope.birthTime", "Enter the birth time as hours and minutes, for example 06:45.");
}
