using Matrimony.Profile.Domain.Entities;

namespace Matrimony.Profile.Domain.Rules;

public static class EducationPrimaryRule
{
    public static void Apply(IReadOnlyList<ProfileEducation> educations, ProfileEducation? preferred)
    {
        var primary = preferred is { IsPrimary: true } ? preferred : educations.FirstOrDefault(education => education.IsPrimary) ?? educations.OrderBy(education => education.DisplayOrder).FirstOrDefault();
        foreach (var education in educations)
        {
            education.MarkPrimary(education == primary);
        }
    }
}
