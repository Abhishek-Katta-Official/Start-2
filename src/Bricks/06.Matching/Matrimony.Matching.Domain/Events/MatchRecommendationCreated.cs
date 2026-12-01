using Matrimony.SharedKernel;

namespace Matrimony.Matching.Domain.Events;

public sealed record MatchRecommendationCreated(Guid RecommendationId, Guid MemberUserId, Guid CandidateUserId, int Score, DateTimeOffset OccurredOn) : IDomainEvent;
