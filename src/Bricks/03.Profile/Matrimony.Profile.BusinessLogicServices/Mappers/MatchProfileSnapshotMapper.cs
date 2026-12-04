using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class MatchProfileSnapshotMapper
{
    public static MatchProfileSnapshot MapToMatchSnapshot(this MemberProfile profile, DateOnly today) =>
        new(
            profile.OwnerUserId,
            profile.Basic.FormatDisplayName(),
            profile.Basic.FormatInitials(),
            profile.Basic.Gender?.ToString(),
            profile.CalculateAge(today),
            profile.Personal.HeightCm,
            profile.Basic.MaritalStatus?.ToString(),
            profile.Lifestyle.Religion,
            profile.Personal.MotherTongue,
            profile.Personal.City,
            profile.Personal.State,
            profile.Career.HighestEducation,
            profile.Career.Occupation,
            profile.Career.AnnualIncomeRange,
            profile.Lifestyle.Diet,
            profile.Lifestyle.Smoking,
            profile.Lifestyle.Drinking,
            profile.Family.FamilyType,
            profile.Family.FamilyValues,
            profile.Lifestyle.HasHoroscopeOptIn,
            profile.Lifestyle.BirthStar,
            profile.UpdatedOn ?? profile.CreatedOn,
            profile.PublishedVersionNumber ?? profile.VersionNumber);
}
