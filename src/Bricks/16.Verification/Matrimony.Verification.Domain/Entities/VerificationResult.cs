using Matrimony.SharedKernel;
using Matrimony.Verification.Domain.Values;

namespace Matrimony.Verification.Domain.Entities;

public sealed class VerificationResult : AuditableEntity
{
    private VerificationResult()
    {
    }

    public Guid VerificationCaseId { get; private set; }

    public Guid MemberUserId { get; private set; }

    public string TypeCode { get; private set; } = string.Empty;

    public string Outcome { get; private set; } = string.Empty;

    public string ScopeStatement { get; private set; } = string.Empty;

    public string ClaimValue { get; private set; } = string.Empty;

    public string Method { get; private set; } = string.Empty;

    public string PolicyVersion { get; private set; } = string.Empty;

    public DateTimeOffset DecidedOn { get; private set; }

    public DateTimeOffset? ValidUntil { get; private set; }

    public static VerificationResult Publish(VerificationCase item, VerificationTypeDefinition type, DateTimeOffset now) => new()
    {
        VerificationCaseId = item.Id,
        MemberUserId = item.MemberUserId,
        TypeCode = item.TypeCode,
        Outcome = item.Status.ToString(),
        ScopeStatement = type.ScopeStatement,
        ClaimValue = item.ClaimValue,
        Method = VerificationTypeDefinition.ManualMethod,
        PolicyVersion = item.PolicyVersion,
        DecidedOn = now,
        ValidUntil = item.ValidUntil
    };
}
