using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.Domain.Sections;

public sealed record HoroscopeDetails(
    bool IsAvailable,
    TimeOnly? BirthTime,
    BirthTimeAccuracy? BirthTimeAccuracy,
    string? BirthPlace,
    string? Rashi,
    int? Pada,
    ManglikStatus? ManglikStatus,
    string? Notes)
{
    public static HoroscopeDetails Empty => new(false, null, null, null, null, null, null, null);

    public bool IsBirthTimeUncertain => BirthTime is null || BirthTimeAccuracy != Enums.BirthTimeAccuracy.Exact;

    public HoroscopeDetails Normalized() =>
        this with
        {
            BirthTime = BirthTimeAccuracy == Enums.BirthTimeAccuracy.Unknown ? null : BirthTime,
            BirthTimeAccuracy = BirthTime is null ? Enums.BirthTimeAccuracy.Unknown : BirthTimeAccuracy ?? Enums.BirthTimeAccuracy.Approximate,
            BirthPlace = BirthPlace.TrimToNull(),
            Rashi = Rashi.TrimToNull(),
            Notes = Notes.TrimToNull(),
        };

    public HoroscopeDetails EnsureValid() =>
        Pada is null or (>= 1 and <= 4)
            ? this
            : throw ProfileErrors.InvalidField("horoscope.pada", "Pada must be between 1 and 4.");
}
