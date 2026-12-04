using Matrimony.Interest.DTOs.Requests;

namespace Matrimony.Interest.DTOs.Responses;

public sealed record InterestPolicyResponse(Guid Id, string Scope, Guid? ScopeId, string Status, int Version, InterestPolicyValues Settings, string? Notes, DateTimeOffset? EffectiveFrom, DateTimeOffset? EffectiveTo);
