namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberRegistrationResponse(Guid Id, Guid MemberId, string? SourceCode, string? SourceName, string RegistrationKind, string RegistrationChannel, Guid? RegisteredByUserId, string? RegistrationReference, Guid? ReferralMemberId, DateTimeOffset RegisteredOn, string RegistrationStatus, string? Metadata);
