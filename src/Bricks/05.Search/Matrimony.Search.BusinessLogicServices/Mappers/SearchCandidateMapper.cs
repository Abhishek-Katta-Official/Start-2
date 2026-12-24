using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.DTOs.Responses;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Search.BusinessLogicServices.Mappers;

public static class SearchCandidateMapper
{
    public static SearchCandidateResponse MapToCandidate(this CandidateSearchDocument document, DateOnly today, MatchScore? score, bool includesAdministration, string? interestStatus = null, ActivityBand? activityBand = null) =>
        new(
            document.CandidateUserId,
            document.ProfileId,
            document.ProfileNumber,
            document.DisplayName,
            document.Initials,
            document.Facts.DateOfBirth?.CalculateAgeOn(today),
            document.Facts.HeightCm,
            document.Facts.MaritalStatus,
            document.Facts.City,
            document.Facts.State,
            document.Facts.Country,
            document.Facts.Religion,
            document.Facts.MotherTongue,
            document.Facts.Education,
            document.Facts.Occupation,
            document.Facts.HasPhoto,
            document.Facts.CompletionPercent,
            score?.Percent,
            score?.MatchedCriteria ?? [],
            document.ProfileUpdatedOn,
            document.JoinedOn,
            includesAdministration ? document.ProfileStatus : null,
            includesAdministration ? document.MemberStatus : null,
            interestStatus is not null,
            activityBand?.ToString(),
            interestStatus,
            VerifiedTypeList.Read(document.VerifiedTypeCodes));
}
