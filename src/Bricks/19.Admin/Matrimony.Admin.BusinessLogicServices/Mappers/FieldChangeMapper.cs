using Matrimony.Admin.Domain.Entities;
using Matrimony.Admin.Domain.Queries;
using Matrimony.Admin.DTOs.Requests;
using Matrimony.Admin.DTOs.Responses;

namespace Matrimony.Admin.BusinessLogicServices.Mappers;

public static class FieldChangeMapper
{
    private const int DefaultTake = 100;

    private const int MaximumTake = 500;

    public static FieldChangeResponse MapToResponse(this FieldChangeRecord record) =>
        new(record.Id, record.SubjectUserId, record.Area, record.Field, record.OldValue, record.NewValue, record.ChangedBy, record.ChangedOn, record.Status.ToString(), record.RevertedOn);

    public static IReadOnlyList<FieldChangeResponse> MapToResponses(this IEnumerable<FieldChangeRecord> records) =>
        records.Select(MapToResponse).ToList();

    public static FieldChangeQuery MapToQuery(this FieldChangeHistoryRequest request) =>
        new(request.MemberUserId, request.ChangedBy, request.Since, Math.Clamp(request.Take ?? DefaultTake, 1, MaximumTake));
}
