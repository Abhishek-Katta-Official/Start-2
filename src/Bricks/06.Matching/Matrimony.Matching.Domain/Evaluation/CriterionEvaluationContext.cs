using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Domain.Evaluation;

public sealed record CriterionEvaluationContext(
    MatchCriterion Criterion,
    MatchProfileSnapshot Candidate,
    string CandidateValue,
    IReadOnlyList<MatchCriterion> SiblingCriteria,
    MatchingFieldDefinition Field);
