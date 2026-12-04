using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.SharedKernel.Search;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class SearchCandidateSnapshotMapper
{
    public static SearchCandidateSnapshot MapToSearchSnapshot(this MemberProfile profile) =>
        new(
            profile.OwnerUserId,
            profile.Id,
            profile.ProfileNumber,
            profile.Status.ToString(),
            profile.VersionNumber,
            profile.Basic.FormatDisplayName(),
            profile.Basic.FormatInitials(),
            profile.Basic.Gender?.ToString(),
            profile.Basic.DateOfBirth,
            profile.Personal.HeightCm,
            profile.Basic.MaritalStatus?.ToString(),
            profile.Basic.NumberOfChildren is { } children ? children > 0 : null,
            profile.Personal.MotherTongue,
            profile.Personal.Country,
            profile.Personal.State,
            profile.Personal.City,
            profile.Family.NativePlace,
            profile.Lifestyle.Religion,
            profile.Lifestyle.Community,
            profile.Lifestyle.Caste,
            profile.Career.HighestEducation,
            profile.Career.EducationField,
            profile.Career.Occupation,
            profile.Career.EmploymentType,
            profile.Career.Industry,
            profile.Career.WorkCountry,
            profile.Career.AnnualIncomeRange,
            profile.Lifestyle.Diet,
            profile.Lifestyle.Smoking,
            profile.Lifestyle.Drinking,
            profile.Lifestyle.FitnessLevel,
            profile.Family.FamilyType,
            profile.Family.FamilyValues,
            profile.Family.FamilyStatus,
            profile.Horoscope.IsAvailable || profile.Lifestyle.HasHoroscopeOptIn,
            profile.Horoscope.Rashi,
            profile.Lifestyle.BirthStar,
            profile.Horoscope.ManglikStatus?.ToString(),
            profile.ApprovedPhotoCount > 0,
            profile.CompletionPercent,
            profile.PublishedOn ?? profile.CreatedOn,
            profile.UpdatedOn ?? profile.CreatedOn);
}
