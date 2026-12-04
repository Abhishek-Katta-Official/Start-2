namespace Matrimony.Search.DTOs.Responses;

public sealed record SearchCandidateResponse(Guid CandidateUserId, Guid? ProfileId, string ProfileNumber, string DisplayName, string Initials, int? Age, int? HeightCm, string? MaritalStatus, string? City, string? State, string? Country, string? Religion, string? MotherTongue, string? Education, string? Occupation, bool HasPhoto, int CompletionPercent, int? CompatibilityScore, IReadOnlyList<string> MatchedCriteria, DateTimeOffset LastUpdatedOn, DateTimeOffset JoinedOn, string? ProfileStatus = null, string? MemberStatus = null);
