namespace Matrimony.SharedKernel.Verification;

public sealed record VerifiedAttribute(string TypeCode, string Label, string ScopeStatement, string Method, DateTimeOffset VerifiedOn, DateTimeOffset? ValidUntil);
