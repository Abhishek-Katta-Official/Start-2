namespace Matrimony.Profile.Domain.Rules;

public static class ProfileEducationLimits
{
    public static void EnsureCapacity(int currentCount)
    {
        if (currentCount >= EducationRules.MaximumRecords) throw ProfileErrors.InvalidField("education.records", $"A profile can list at most {EducationRules.MaximumRecords} qualifications.");
    }
}
