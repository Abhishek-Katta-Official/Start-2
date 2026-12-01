using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.Domain.Sections;

public sealed record CareerDetails(string? HighestEducation, string? EducationField, string? Occupation, string? Employer, string? AnnualIncomeRange)
{
    public static CareerDetails Empty => new(null, null, null, null, null);

    public bool IsComplete => RequiredFields.AreAllPresent(HighestEducation, Occupation);

    public IReadOnlyList<string> ListMissingMandatoryFields() => [];

    public CareerDetails Normalized() =>
        this with
        {
            HighestEducation = HighestEducation.TrimToNull(),
            EducationField = EducationField.TrimToNull(),
            Occupation = Occupation.TrimToNull(),
            Employer = Employer.TrimToNull(),
            AnnualIncomeRange = AnnualIncomeRange.TrimToNull(),
        };
}
