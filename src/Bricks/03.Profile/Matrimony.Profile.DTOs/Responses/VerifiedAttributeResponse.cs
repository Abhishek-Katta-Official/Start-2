namespace Matrimony.Profile.DTOs.Responses;

public sealed record VerifiedAttributeResponse(string TypeCode, string Label, string ScopeStatement, string Method, DateTimeOffset VerifiedOn, DateTimeOffset? ValidUntil);
