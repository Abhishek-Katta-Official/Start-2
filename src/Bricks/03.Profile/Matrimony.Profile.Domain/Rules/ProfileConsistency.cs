using Matrimony.Profile.Domain.Entities;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfileConsistency
{
    public const int YoungestGraduationAge = 14;

    public static IReadOnlyList<string> ListIssues(MemberProfile profile) =>
        new[]
        {
            profile.Basic.DateOfBirth is { } birthDate && profile.Educations.Any(education => education.CompletionYear < birthDate.Year + YoungestGraduationAge) ? "An education record ends before the candidate could have finished it." : null,
            profile.Horoscope.IsAvailable && profile.Horoscope.Rashi.IsBlank() && profile.Lifestyle.BirthStar.IsBlank() ? "A horoscope is marked available but has no rashi or birth star." : null,
            !profile.Career.Employer.IsBlank() && profile.Career.Occupation.IsBlank() ? "An employer is given without an occupation." : null,
            profile.Career.IncomeMinimum is not null && profile.Career.IncomeDisclosure is null ? "An income amount is given without saying how it may be shown." : null,
        }
        .OfType<string>()
        .ToList();
}
