using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.Domain.Sections;

public sealed record CareerDetails(
    string? HighestEducation,
    string? EducationField,
    string? Occupation,
    string? Employer,
    string? AnnualIncomeRange,
    string? EmploymentType = null,
    string? JobTitle = null,
    string? Industry = null,
    string? WorkCity = null,
    string? WorkCountry = null,
    IncomeDisclosure? IncomeDisclosure = null,
    string? IncomeCurrency = null,
    decimal? IncomeMinimum = null,
    decimal? IncomeMaximum = null)
{
    public static CareerDetails Empty => new(null, null, null, null, null);

    public bool HidesExactIncome => IncomeDisclosure is null or Enums.IncomeDisclosure.RangeOnly or Enums.IncomeDisclosure.NotDisclosed;

    public CareerDetails Normalized() =>
        this with
        {
            HighestEducation = HighestEducation.TrimToNull(),
            EducationField = EducationField.TrimToNull(),
            Occupation = Occupation.TrimToNull(),
            Employer = Employer.TrimToNull(),
            AnnualIncomeRange = IncomeDisclosure == Enums.IncomeDisclosure.NotDisclosed ? null : AnnualIncomeRange.TrimToNull(),
            EmploymentType = EmploymentType.TrimToNull(),
            JobTitle = JobTitle.TrimToNull(),
            Industry = Industry.TrimToNull(),
            WorkCity = WorkCity.TrimToNull(),
            WorkCountry = WorkCountry.TrimToNull(),
            IncomeCurrency = IncomeCurrency.TrimToNull()?.ToUpperInvariant(),
            IncomeMinimum = IncomeDisclosure == Enums.IncomeDisclosure.NotDisclosed ? null : IncomeMinimum,
            IncomeMaximum = IncomeDisclosure == Enums.IncomeDisclosure.NotDisclosed ? null : IncomeMaximum,
        };

    public CareerDetails EnsureValid() => IncomeRules.EnsureValid(this);
}
