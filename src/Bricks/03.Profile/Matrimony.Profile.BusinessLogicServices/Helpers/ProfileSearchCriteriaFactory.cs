using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Queries;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public static class ProfileSearchCriteriaFactory
{
    private const int SearchLimit = 500;

    public static ProfileSearchCriteria Create(ProfileSearchRequest request, IReadOnlyList<MemberProfileStatus> statuses, Guid? excludedOwnerUserId, DateOnly today) =>
        new(
            request.IsPublishedOnly ? [MemberProfileStatus.Published] : statuses,
            excludedOwnerUserId,
            EnumReader.ReadOptional<Gender>(request.Gender, "Gender"),
            request.MaxAge is { } maxAge ? today.AddYears(-(maxAge + 1)).AddDays(1) : null,
            request.MinAge is { } minAge ? today.AddYears(-minAge) : null,
            request.MinHeightCm,
            request.MaxHeightCm,
            request.Religions.CleanDistinct(),
            request.MotherTongues.CleanDistinct(),
            request.Cities.CleanDistinct(),
            request.Educations.CleanDistinct(),
            request.MaritalStatuses.CleanDistinct().Select(value => EnumReader.Read<MaritalStatus>(value, "Marital status")).ToList(),
            SearchLimit,
            request.Text.TrimToNull(),
            request.OwnerUserIds ?? []);

    public static bool UsesAdvancedFilters(this ProfileSearchRequest request) =>
        request.MinHeightCm.HasValue || request.MaxHeightCm.HasValue || request.Educations is { Count: > 0 } || request.MotherTongues is { Count: > 0 };

    public static int ReadPage(this ProfileSearchRequest request) => Math.Max(1, request.Page);

    public static int ReadPageSize(this ProfileSearchRequest request) => Math.Clamp(request.PageSize, 1, 100);
}
