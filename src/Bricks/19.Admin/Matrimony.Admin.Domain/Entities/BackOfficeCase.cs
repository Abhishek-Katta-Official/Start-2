using Matrimony.Admin.Domain.Enums;
using Matrimony.Admin.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Admin.Domain.Entities;

public sealed class BackOfficeCase : AuditableEntity
{
    private BackOfficeCase()
    {
    }

    public BackOfficeCaseType Type { get; private set; }

    public Guid? MemberUserId { get; private set; }

    public string Summary { get; private set; } = string.Empty;

    public decimal? Amount { get; private set; }

    public BackOfficeCaseStatus Status { get; private set; }

    public Guid RaisedByUserId { get; private set; }

    public string? Resolution { get; private set; }

    public DateTimeOffset? ResolvedOn { get; private set; }

    public Guid? ResolvedByUserId { get; private set; }

    public static BackOfficeCase Open(BackOfficeCaseType type, Guid? memberUserId, string? summary, decimal? amount, Guid raisedByUserId) => new()
    {
        Type = type,
        MemberUserId = memberUserId,
        Summary = BackOfficeCaseRules.RequireSummary(summary),
        Amount = amount,
        Status = BackOfficeCaseStatus.Pending,
        RaisedByUserId = raisedByUserId
    };

    public void Decide(BackOfficeCaseStatus decision, string? reason, Guid actorUserId, DateTimeOffset now)
    {
        BackOfficeCaseRules.EnsureOpen(Status);
        Resolution = decision == BackOfficeCaseStatus.Approved ? reason?.Trim() : BackOfficeCaseRules.RequireReason(reason);
        Status = decision;
        ResolvedOn = now;
        ResolvedByUserId = actorUserId;
    }
}
