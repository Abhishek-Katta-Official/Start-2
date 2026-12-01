namespace Matrimony.Admin.DTOs.Requests;

public sealed record FieldChangeHistoryRequest(Guid? MemberUserId, string? ChangedBy, DateTimeOffset? Since, int? Take);
