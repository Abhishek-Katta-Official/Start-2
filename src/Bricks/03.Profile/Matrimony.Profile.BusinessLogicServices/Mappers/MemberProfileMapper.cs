using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.Profile.Models.ValueObjects;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class MemberProfileMapper
{
    public static MyProfileResponse MapToMine(this MemberProfile profile, ProfileCompletionResult completion, IEnumerable<ProfileMedia> photos) =>
        new(
            profile.Id,
            profile.OwnerUserId,
            profile.ProfileNumber,
            profile.ProfileFor.ToString(),
            profile.ManagedBy.ToString(),
            profile.Status.ToString(),
            profile.VersionNumber,
            profile.PublishedVersionNumber,
            completion.Percent,
            profile.QualityScore,
            profile.IsReviewRequired,
            completion.Sections.Where(section => section.IsComplete).Select(section => section.Section.ToString()).ToList(),
            completion.Sections.Select(section => new SectionCompletionResponse(section.Section.ToString(), section.Weight, section.Percent, section.MissingFieldCodes)).ToList(),
            completion.MissingLabels,
            completion.MissingRequired.Select(field => field.Code).ToList(),
            ProfileConsistency.ListIssues(profile),
            profile.RejectionReason,
            profile.SubmittedOn,
            profile.ReviewedOn,
            profile.PublishedOn,
            profile.UnpublishReason,
            profile.ArchivedOn,
            profile.UpdatedOn ?? profile.CreatedOn,
            profile.Basic.MapToSection(),
            profile.Personal.MapToSection(),
            profile.Family.MapToSection(),
            profile.Career.MapToSection(),
            profile.Lifestyle.MapToSection(),
            profile.Horoscope.MapToSection(),
            profile.Contact.MapToSection(),
            profile.Educations.MapToResponses(),
            photos.MapToResponses());

    public static ProfileCardResponse MapToCard(this MemberProfile profile, DateOnly today, MatchEvaluation? evaluation = null) =>
        new(
            profile.Id,
            profile.OwnerUserId,
            profile.Basic.FormatDisplayName(),
            profile.Basic.FormatInitials(),
            profile.CalculateAge(today),
            profile.Basic.Gender?.ToString(),
            profile.Personal.HeightCm,
            profile.Personal.City,
            profile.Personal.State,
            profile.Lifestyle.Religion,
            profile.Lifestyle.Community,
            profile.Personal.MotherTongue,
            profile.Career.HighestEducation,
            profile.Career.Occupation,
            profile.Basic.MaritalStatus?.ToString(),
            profile.Status.ToString(),
            profile.CompletionPercent,
            profile.SubmittedOn,
            evaluation?.Score,
            evaluation?.MatchedCriteria ?? [],
            profile.ProfileNumber,
            profile.QualityScore);

    public static IReadOnlyList<ProfileCardResponse> MapToCards(this IEnumerable<MemberProfile> profiles, DateOnly today) =>
        profiles.Select(profile => profile.MapToCard(today)).ToList();

    public static MemberProfileStatistics MapToStatistics(this IReadOnlyList<MemberProfile> profiles) =>
        new(profiles.Count, profiles.Count(profile => profile.Status == MemberProfileStatus.Published), profiles.Count(profile => profile.Status is MemberProfileStatus.Suspended or MemberProfileStatus.Archived));

    public static MemberProfileStatisticsResponse MapToResponse(this MemberProfileStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
