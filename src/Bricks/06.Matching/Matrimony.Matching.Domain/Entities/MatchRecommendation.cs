using Matrimony.Matching.Domain.Enums;
using Matrimony.Matching.Domain.Events;
using Matrimony.Matching.Domain.Scoring;
using Matrimony.SharedKernel;

namespace Matrimony.Matching.Domain.Entities;

public sealed class MatchRecommendation : AuditableEntity
{
    private MatchRecommendation()
    {
    }

    public Guid MemberUserId { get; private set; }

    public Guid CandidateUserId { get; private set; }

    public DateOnly RecommendedOn { get; private set; }

    public int Score { get; private set; }

    public int MaxScore { get; private set; }

    public RecommendationSource Source { get; private set; }

    public RecommendationStatus Status { get; private set; }

    public string? MatchmakerNote { get; private set; }

    public List<string> MatchedCriteria { get; private set; } = [];

    public List<string> MissedCriteria { get; private set; } = [];

    public static MatchRecommendation Create(MatchParty member, MatchParty candidate, MatchEvaluation evaluation, MatchOverride? matchmakerPick, DateTimeOffset now)
    {
        var recommendation = new MatchRecommendation
        {
            MemberUserId = member.UserId,
            CandidateUserId = candidate.UserId,
            RecommendedOn = DateOnly.FromDateTime(now.UtcDateTime),
            Score = evaluation.Score,
            MaxScore = evaluation.MaxScore,
            Source = matchmakerPick is null ? RecommendationSource.Engine : RecommendationSource.Matchmaker,
            Status = RecommendationStatus.Active,
            MatchmakerNote = matchmakerPick?.Note,
            MatchedCriteria = [.. evaluation.MatchedCriteria],
            MissedCriteria = [.. evaluation.MissedCriteria],
        };
        recommendation.Raise(new MatchRecommendationCreated(recommendation.Id, member.UserId, candidate.UserId, evaluation.Score, now));
        return recommendation;
    }

    public void Dismiss() => Status = RecommendationStatus.Dismissed;
}
