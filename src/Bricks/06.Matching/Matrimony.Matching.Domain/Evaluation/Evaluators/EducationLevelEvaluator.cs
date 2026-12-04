using Matrimony.Matching.Domain.Enums;

namespace Matrimony.Matching.Domain.Evaluation.Evaluators;

public sealed class EducationLevelEvaluator : ICriterionEvaluator
{
    public string EvaluatorType => EvaluatorTypes.EducationLevel;

    public string Version => "1.0.0";

    public CriterionVerdict Evaluate(CriterionEvaluationContext context) =>
        EducationLevels.RankOf(context.CandidateValue) is not { } rank
            ? CriterionVerdict.Without(CriterionOutcome.InvalidData, ReasonCodes.For(context.Criterion.FieldCode, ReasonCodes.Unmapped))
            : Judge(context, rank, context.Criterion.Values.Select(EducationLevels.RankOf).OfType<int>().ToList());

    private static CriterionVerdict Judge(CriterionEvaluationContext context, int rank, IReadOnlyList<int> wanted) =>
        context.Criterion.IsNegated || wanted.Count == 0 ? LookupEvaluator.Judge(context.Criterion.FieldCode, wanted.Contains(rank), context.Criterion.IsNegated, wanted.Count == 0)
        : wanted.Contains(rank) ? CriterionVerdict.Matched(ReasonCodes.For(context.Criterion.FieldCode, ReasonCodes.ValueInList))
        : rank > wanted.Max() ? CriterionVerdict.Matched(ReasonCodes.For(context.Criterion.FieldCode, ReasonCodes.ExceedsRequirement))
        : rank == wanted.Min() - 1 ? CriterionVerdict.Partial(ReasonCodes.For(context.Criterion.FieldCode, ReasonCodes.JustBelowRequirement))
        : CriterionVerdict.Missed(ReasonCodes.For(context.Criterion.FieldCode, ReasonCodes.ValueNotInList));
}
