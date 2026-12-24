using System.Globalization;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Profiles;
using Matrimony.SharedKernel.Verification;

namespace Matrimony.Verification.Domain.Rules;

public static class VerificationClaims
{
    public static string? Describe(string typeCode, ProfileClaims? claims) => typeCode switch
    {
        _ when claims is null => null,
        VerificationTypeCodes.Age => claims.DateOfBirth?.ToString("d MMMM yyyy", CultureInfo.InvariantCulture),
        VerificationTypeCodes.Education => Join(claims.Education, claims.EducationField),
        VerificationTypeCodes.Employment => Join(claims.Occupation, claims.EmploymentType),
        _ => null,
    };

    public static string Require(string typeCode, ProfileClaims? claims) =>
        Describe(typeCode, claims) ?? throw VerificationErrors.Invalid("claim_missing", "Fill in this detail on the profile first, so there is something to check.");

    private static string? Join(string? main, string? detail) =>
        main.TrimToNull() is not { } value ? null : detail.TrimToNull() is { } more ? $"{value}, {more}" : value;
}
