namespace Matrimony.Matchmaker.DTOs.Responses;

public sealed record MatchmakerPermissionResponse(
    Guid Id,
    IReadOnlyList<string> Actions,
    string Method,
    string? Note,
    string? RecordedByName,
    DateTimeOffset GrantedOn,
    DateTimeOffset ExpiresOn);
