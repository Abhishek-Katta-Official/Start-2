namespace Matrimony.Profile.DTOs.Sections;

public sealed record CareerSection(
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
    string? IncomeDisclosure = null,
    string? IncomeCurrency = null,
    decimal? IncomeMinimum = null,
    decimal? IncomeMaximum = null);
