using Matrimony.Matching.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Matching.Domain.Entities;

public sealed class MatchCandidate : Entity
{
    private MatchCandidate()
    {
    }

    public MatchCandidateStatus Status { get; private set; }

    public DateTimeOffset CreatedOn { get; private set; }

    public static MatchCandidate Create() => new()
    {
        Status = MatchCandidateStatus.Pending,
        CreatedOn = DateTimeOffset.UtcNow
    };

    public void Activate() => Status = MatchCandidateStatus.Active;

    public void Archive() => Status = MatchCandidateStatus.Archived;
}
