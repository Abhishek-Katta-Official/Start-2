using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Queries;

namespace Matrimony.Profile.Infrastructure.Repositories.Querying;

public static class ProfileSearchQueryExtensions
{
    public static IQueryable<MemberProfile> ApplyCriteria(this IQueryable<MemberProfile> query, ProfileSearchCriteria criteria) =>
        query
            .Where(profile => criteria.Statuses.Contains(profile.Status))
            .WhereOwnerIsNot(criteria.ExcludedOwnerUserId)
            .WhereGenderIs(criteria.Gender)
            .WhereBornBetween(criteria.BornOnOrAfter, criteria.BornOnOrBefore)
            .WhereHeightBetween(criteria.MinHeightCm, criteria.MaxHeightCm)
            .WhereListsMatch(criteria)
            .WhereTextMatches(criteria.Text)
            .Where(profile => criteria.OwnerUserIds.Count == 0 || criteria.OwnerUserIds.Contains(profile.OwnerUserId));

    private static IQueryable<MemberProfile> WhereTextMatches(this IQueryable<MemberProfile> query, string? text) =>
        text is null ? query : query.Where(profile => (profile.Basic.FirstName + " " + profile.Basic.LastName).Contains(text) || profile.Basic.DisplayName!.Contains(text) || profile.ProfileNumber.Contains(text) || profile.Personal.City!.Contains(text));

    private static IQueryable<MemberProfile> WhereOwnerIsNot(this IQueryable<MemberProfile> query, Guid? ownerUserId) =>
        ownerUserId is { } excluded ? query.Where(profile => profile.OwnerUserId != excluded) : query;

    private static IQueryable<MemberProfile> WhereGenderIs(this IQueryable<MemberProfile> query, Gender? gender) =>
        gender is { } value ? query.Where(profile => profile.Basic.Gender == value) : query;

    private static IQueryable<MemberProfile> WhereBornBetween(this IQueryable<MemberProfile> query, DateOnly? earliest, DateOnly? latest) =>
        query
            .Where(profile => earliest == null || profile.Basic.DateOfBirth >= earliest)
            .Where(profile => latest == null || profile.Basic.DateOfBirth <= latest);

    private static IQueryable<MemberProfile> WhereHeightBetween(this IQueryable<MemberProfile> query, int? minimum, int? maximum) =>
        query
            .Where(profile => minimum == null || profile.Personal.HeightCm >= minimum)
            .Where(profile => maximum == null || profile.Personal.HeightCm <= maximum);

    private static IQueryable<MemberProfile> WhereListsMatch(this IQueryable<MemberProfile> query, ProfileSearchCriteria criteria) =>
        query
            .Where(profile => criteria.Religions.Count == 0 || criteria.Religions.Contains(profile.Lifestyle.Religion!))
            .Where(profile => criteria.MotherTongues.Count == 0 || criteria.MotherTongues.Contains(profile.Personal.MotherTongue!))
            .Where(profile => criteria.Cities.Count == 0 || criteria.Cities.Contains(profile.Personal.City!))
            .Where(profile => criteria.Educations.Count == 0 || criteria.Educations.Contains(profile.Career.HighestEducation!))
            .Where(profile => criteria.MaritalStatuses.Count == 0 || criteria.MaritalStatuses.Contains(profile.Basic.MaritalStatus!.Value));
}
