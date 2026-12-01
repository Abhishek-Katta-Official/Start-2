using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Queries;
using Matrimony.Identity.DTOs.Requests;
using Matrimony.Identity.DTOs.Responses;

namespace Matrimony.Identity.BusinessLogicServices.Mappers;

public static class UserSearchMapper
{
    public static UserSearchCriteria MapToCriteria(this UserSearchRequest request) =>
        new(string.IsNullOrWhiteSpace(request.Text) ? null : request.Text.Trim(),
            Enum.TryParse<UserAccountStatus>(request.Status, true, out var status) ? status : null,
            request.IsStaff,
            Math.Max(1, request.Page ?? 1),
            Math.Clamp(request.PageSize ?? 25, 1, 100));

    public static UserPageResponse MapToPage(this UserSearchResult result, UserSearchCriteria criteria) =>
        new(result.Users.Select(user => user.MapToSummary()).ToList(), result.TotalCount, criteria.Page, criteria.PageSize);
}
