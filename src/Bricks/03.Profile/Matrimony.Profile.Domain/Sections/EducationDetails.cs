using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.Domain.Sections;

public sealed record EducationDetails(
    string? Level,
    string? Qualification,
    string? Specialization,
    string? Institution,
    string? University,
    string? Country,
    int? CompletionYear,
    bool IsCurrentlyStudying,
    bool IsPrimary,
    int DisplayOrder)
{
    public EducationDetails Normalized() =>
        this with
        {
            Level = Level.TrimToNull(),
            Qualification = Qualification.TrimToNull(),
            Specialization = Specialization.TrimToNull(),
            Institution = Institution.TrimToNull(),
            University = University.TrimToNull(),
            Country = Country.TrimToNull(),
        };

    public EducationDetails EnsureValid(DateOnly today) => EducationRules.EnsureValid(this, today);
}
