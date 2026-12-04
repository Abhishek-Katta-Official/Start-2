using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Domain.Evaluation.Evaluators;

public sealed class LocationEvaluator : ICriterionEvaluator
{
    public string EvaluatorType => EvaluatorTypes.Location;

    public string Version => "1.0.0";

    public CriterionVerdict Evaluate(CriterionEvaluationContext context) =>
        !context.Criterion.IsNegated && !context.Criterion.Values.ContainsValue(context.CandidateValue) && IsInPreferredState(context)
            ? CriterionVerdict.Partial(ReasonCodes.For(context.Criterion.FieldCode, ReasonCodes.SameState))
            : LookupEvaluator.Judge(context.Criterion.FieldCode, context.Criterion.Values.ContainsValue(context.CandidateValue), context.Criterion.IsNegated, context.Criterion.Values.Count == 0);

    private static bool IsInPreferredState(CriterionEvaluationContext context) =>
        context.SiblingCriteria.Any(criterion =>
            string.Equals(criterion.FieldCode, PreferenceFieldCodes.PreferredState, StringComparison.OrdinalIgnoreCase)
            && !criterion.IsNegated
            && criterion.Values.ContainsValue(context.Candidate.State));
}
