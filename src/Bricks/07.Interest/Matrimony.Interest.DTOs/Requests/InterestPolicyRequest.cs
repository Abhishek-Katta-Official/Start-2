namespace Matrimony.Interest.DTOs.Requests;

public sealed record InterestPolicyRequest(string Scope, Guid? ScopeId, InterestPolicyValues Settings, string? Notes);
