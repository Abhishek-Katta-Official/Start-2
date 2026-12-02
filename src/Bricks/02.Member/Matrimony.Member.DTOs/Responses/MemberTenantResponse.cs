namespace Matrimony.Member.DTOs.Responses;

public sealed record MemberTenantResponse(Guid Id, Guid TenantId, string MembershipStatus, bool IsPrimary, DateTimeOffset JoinedOn, DateTimeOffset? LeftOn, string? ExternalMemberReference);
