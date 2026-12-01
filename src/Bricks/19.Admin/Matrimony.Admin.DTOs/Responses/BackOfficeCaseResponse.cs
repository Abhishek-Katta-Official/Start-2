namespace Matrimony.Admin.DTOs.Responses;

public sealed record BackOfficeCaseResponse(
    Guid Id,
    string Type,
    Guid? MemberUserId,
    string Summary,
    decimal? Amount,
    string Status,
    Guid RaisedByUserId,
    string? Resolution,
    DateTimeOffset? ResolvedOn,
    DateTimeOffset CreatedOn);
