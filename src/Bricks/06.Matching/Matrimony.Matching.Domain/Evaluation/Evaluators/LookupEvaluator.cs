namespace Matrimony.Matching.Domain.Evaluation.Evaluators;

public sealed class LookupEvaluator : ICriterionEvaluator
{
    public string EvaluatorType => EvaluatorTypes.Lookup;

    public string Version => "1.0.0";

    public CriterionVerdict Evaluate(CriterionEvaluationContext context) =>
        Judge(context.Criterion.FieldCode, context.Criterion.Values.ContainsValue(context.CandidateValue), context.Criterion.IsNegated, context.Criterion.Values.Count == 0);

    public static CriterionVerdict Judge(string fieldCode, bool isListed, bool isNegated, bool hasNoValues) =>
        hasNoValues ? CriterionVerdict.Without(Enums.CriterionOutcome.NotApplicable, ReasonCodes.For(fieldCode, ReasonCodes.NoValuesSet))
        : isNegated && isListed ? CriterionVerdict.Missed(ReasonCodes.For(fieldCode, ReasonCodes.ExcludedValuePresent))
        : isNegated ? CriterionVerdict.Matched(ReasonCodes.For(fieldCode, ReasonCodes.ExcludedValueAbsent))
        : isListed ? CriterionVerdict.Matched(ReasonCodes.For(fieldCode, ReasonCodes.ValueInList))
        : CriterionVerdict.Missed(ReasonCodes.For(fieldCode, ReasonCodes.ValueNotInList));
}
