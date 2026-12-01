using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.Profile.Models.ValueObjects;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class MemberProfileMapper
{
    public static MyProfileResponse MapToMine(this MemberProfile profile) =>
        new(
            profile.Id,
            profile.Status.ToString(),
            ProfileCompletion.CalculatePercent(profile),
            ProfileCompletion.ListCompletedSections(profile).Select(section => section.ToString()).ToList(),
            ProfileCompletion.ListMissingMandatoryFields(profile),
            profile.RejectionReason,
            profile.SubmittedOn,
            profile.ReviewedOn,
            profile.Basic.MapToSection(),
            profile.Personal.MapToSection(),
            profile.Family.MapToSection(),
            profile.Career.MapToSection(),
            profile.Lifestyle.MapToSection(),
            profile.Contact.MapToSection());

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
            ProfileCompletion.CalculatePercent(profile),
            profile.SubmittedOn,
            evaluation?.Score,
            evaluation?.MatchedCriteria ?? []);

    public static IReadOnlyList<ProfileCardResponse> MapToCards(this IEnumerable<MemberProfile> profiles, DateOnly today) =>
        profiles.Select(profile => profile.MapToCard(today)).ToList();

    public static MemberProfileStatistics MapToStatistics(this IReadOnlyList<MemberProfile> profiles) =>
        new(profiles.Count, profiles.Count(profile => profile.Status == MemberProfileStatus.Published), profiles.Count(profile => profile.Status == MemberProfileStatus.Suspended));

    public static MemberProfileStatisticsResponse MapToResponse(this MemberProfileStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
