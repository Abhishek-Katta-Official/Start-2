using Matrimony.Matching.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Matching.Domain.Entities;

public sealed class MatchCandidate : AuditableEntity
{
    private MatchCandidate()
    {
    }

    public MatchCandidateStatus Status { get; private set; }

    public static MatchCandidate Create() => new()
    {
        Status = MatchCandidateStatus.Pending
    };

    public void Activate() => Status = MatchCandidateStatus.Active;

    public void Archive() => Status = MatchCandidateStatus.Archived;
}
