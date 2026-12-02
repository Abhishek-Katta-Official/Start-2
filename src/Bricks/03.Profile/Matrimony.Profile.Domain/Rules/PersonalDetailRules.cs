using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Sections;

namespace Matrimony.Profile.Domain.Rules;

public static class PersonalDetailRules
{
    public const int MaximumChildren = 10;

    private static readonly DateOnly EarliestBirthDate = new(1900, 1, 1);

    public static BasicDetails EnsureValid(BasicDetails details, DateOnly today)
    {
        FieldChecks.EnsureAll(
            (details.DateOfBirth is { } birthDate && (birthDate >= today || birthDate < EarliestBirthDate), "basic.dateOfBirth", "Date of birth must be a real date in the past."),
            (details.NumberOfChildren is < 0 or > MaximumChildren, "basic.numberOfChildren", $"Number of children must be between 0 and {MaximumChildren}."),
            (details.MaritalStatus == MaritalStatus.NeverMarried && details.NumberOfChildren is > 0, "basic.numberOfChildren", "Children can only be recorded when the marital status is divorced, widowed or separated."));
        return details;
    }
}
