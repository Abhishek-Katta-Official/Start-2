using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Search;

namespace Matrimony.Search.BusinessLogicServices.Mappers;

public static class CandidateIndexEntryMapper
{
    public static CandidateIndexEntry MapToIndexEntry(this SearchCandidateSnapshot snapshot, string? memberStatus, MemberPlacement placement) =>
        new(snapshot.ProfileId, snapshot.ProfileNumber, snapshot.ProfileStatus, memberStatus, placement.TenantId, placement.BranchId, snapshot.DisplayName, snapshot.Initials, snapshot.MapToFacts(), snapshot.VersionNumber, snapshot.JoinedOn, snapshot.UpdatedOn);

    public static CandidateFacts MapToFacts(this SearchCandidateSnapshot snapshot) =>
        new(
            snapshot.Gender, snapshot.DateOfBirth, snapshot.HeightCm, snapshot.MaritalStatus, snapshot.HasChildren, snapshot.MotherTongue,
            snapshot.Country, snapshot.State, snapshot.City, snapshot.NativePlace, snapshot.Religion, snapshot.Community, snapshot.Caste,
            snapshot.Education, snapshot.EducationField, snapshot.Occupation, snapshot.EmploymentType, snapshot.Industry, snapshot.WorkCountry, snapshot.IncomeRange,
            snapshot.Diet, snapshot.Smoking, snapshot.Drinking, snapshot.FitnessLevel, snapshot.FamilyType, snapshot.FamilyValues, snapshot.FamilyStatus,
            snapshot.HasHoroscope, snapshot.Rashi, snapshot.Nakshatra, snapshot.ManglikStatus, snapshot.HasPhoto, snapshot.CompletionPercent);
}
