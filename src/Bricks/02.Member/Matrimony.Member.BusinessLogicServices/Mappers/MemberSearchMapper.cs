using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Queries;
using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Authorization;

namespace Matrimony.Member.BusinessLogicServices.Mappers;

public static class MemberSearchMapper
{
    public static MemberSearchCriteria MapToCriteria(this MemberSearchRequest request, StaffScope scope) =>
        new(
            scope,
            request.Text,
            EnumReader.ReadOptional<MemberType>(request.MemberType, "Member type"),
            EnumReader.ReadOptional<MemberAccountStatus>(request.Status, "Status"),
            request.RegisteredFrom,
            request.RegisteredTo,
            EnumReader.ReadOptional<RegistrationChannel>(request.Channel, "Registration channel"),
            string.IsNullOrWhiteSpace(request.SourceCode) ? null : request.SourceCode.Trim().ToUpperInvariant(),
            request.TenantId,
            request.BranchId,
            request.PrimaryManagerUserId,
            string.IsNullOrWhiteSpace(request.TagCode) ? null : request.TagCode.Trim().ToUpperInvariant(),
            request.IncludeTestRecords ?? false,
            request.SortBy ?? "registeredOn",
            request.Descending ?? true,
            Math.Max(1, request.Page ?? 1),
            Math.Clamp(request.PageSize ?? 25, 1, 100));

    public static MemberSearchCriteria MapToListAllCriteria(StaffScope scope) =>
        new(scope, null, null, null, null, null, null, null, null, null, null, null, true, "registeredOn", false, 1, 10_000);

    public static MemberSearchResponse MapToResponse(this MemberSearchResult result, MemberSearchCriteria criteria) =>
        new(result.Rows.Select(MapToItem).ToList(), result.TotalCount, criteria.Page, criteria.PageSize);

    private static MemberListItemResponse MapToItem(MemberSearchRow row) =>
        new(row.Member.Id, row.Member.PublicId, row.Member.UserId, row.Member.MemberNumber, row.Member.MemberType.ToString(), row.Member.Status.ToString(),
            row.Channel?.ToString(), row.SourceCode, row.TenantId, row.BranchId, row.Member.RegisteredOn, row.PrimaryManagerUserId, row.Member.IsTestRecord);
}
