namespace Matrimony.PrivacySafety.DTOs.Responses;

public sealed record AbuseReportResponse(Guid Id, string Status, DateTimeOffset CreatedOn);
