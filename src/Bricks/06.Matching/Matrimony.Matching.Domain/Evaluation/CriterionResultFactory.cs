using Matrimony.Matching.Domain.Enums;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Domain.Evaluation;

public static class CriterionResultFactory
{
    public static CriterionResult Create(MatchCriterion criterion, MatchingFieldDefinition? field, CriterionVerdict verdict, string evaluatorVersion) =>
        Create(criterion, field, verdict, evaluatorVersion, WeightOf(criterion, field), ScoreOf(criterion, verdict));

    private static CriterionResult Create(MatchCriterion criterion, MatchingFieldDefinition? field, CriterionVerdict verdict, string evaluatorVersion, decimal weight, decimal? score) =>
        new(
            criterion.FieldCode.ToUpperInvariant(),
            field?.Category ?? MatchCategory.Custom,
            criterion.Mode,
            criterion.Operator,
            verdict.Outcome,
            weight,
            score,
            score is { } earned && weight > 0 ? weight * earned : null,
            verdict.ReasonCode,
            evaluatorVersion,
            field?.IsSensitive ?? false,
            criterion.UnknownPolicy);

    private static decimal WeightOf(MatchCriterion criterion, MatchingFieldDefinition? field) =>
        criterion.Mode == MatchCriterionMode.Preferred && field is { IsEnabled: true } ? Math.Max(0m, criterion.Weight ?? field.DefaultWeight) : 0m;

    private static decimal? ScoreOf(MatchCriterion criterion, CriterionVerdict verdict) =>
        verdict.Outcome is CriterionOutcome.Unknown or CriterionOutcome.NotDisclosed && criterion.UnknownPolicy == MatchUnknownPolicy.AsMismatch ? 0m : verdict.NormalizedScore;
}
