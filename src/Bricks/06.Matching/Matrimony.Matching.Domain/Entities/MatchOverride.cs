using Matrimony.Matching.Domain.Enums;
using Matrimony.Matching.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Matching.Domain.Entities;

public sealed class MatchOverride : AuditableEntity
{
    private MatchOverride()
    {
    }

    public Guid MemberUserId { get; private set; }

    public Guid CandidateUserId { get; private set; }

    public MatchOverrideKind Kind { get; private set; }

    public string Note { get; private set; } = string.Empty;

    public Guid MatchmakerUserId { get; private set; }

    public bool IsInclusion => Kind == MatchOverrideKind.Include;

    public static MatchOverride Create(Guid memberUserId, Guid candidateUserId, MatchOverrideKind kind, string? note, Guid matchmakerUserId) =>
        new()
        {
            MemberUserId = memberUserId,
            CandidateUserId = MatchOverrideRules.EnsureDifferentMember(memberUserId, candidateUserId),
            Kind = kind,
            Note = MatchOverrideRules.RequireNote(note),
            MatchmakerUserId = matchmakerUserId,
        };
}
