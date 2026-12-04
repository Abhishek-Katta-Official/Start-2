using System.Globalization;
using Matrimony.Matching.Domain.Enums;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Domain.Evaluation.Evaluators;

public sealed class NumericRangeEvaluator : ICriterionEvaluator
{
    public string EvaluatorType => EvaluatorTypes.NumericRange;

    public string Version => "1.0.0";

    public CriterionVerdict Evaluate(CriterionEvaluationContext context) =>
        !decimal.TryParse(context.CandidateValue, NumberStyles.Number, CultureInfo.InvariantCulture, out var value)
            ? CriterionVerdict.Without(CriterionOutcome.InvalidData, ReasonCodes.For(context.Criterion.FieldCode, ReasonCodes.NotNumeric))
            : Judge(context.Criterion, DistanceOutside(value, LowerBound(context.Criterion), UpperBound(context.Criterion)), context.Field.PartialTolerance);

    private static CriterionVerdict Judge(MatchCriterion criterion, decimal? distance, decimal tolerance) =>
        distance is null ? CriterionVerdict.Without(CriterionOutcome.NotApplicable, ReasonCodes.For(criterion.FieldCode, ReasonCodes.NoRangeSet))
        : distance == 0 ? CriterionVerdict.Matched(ReasonCodes.For(criterion.FieldCode, ReasonCodes.InRange))
        : distance <= tolerance ? CriterionVerdict.Partial(ReasonCodes.For(criterion.FieldCode, ReasonCodes.NearRange))
        : CriterionVerdict.Missed(ReasonCodes.For(criterion.FieldCode, ReasonCodes.OutOfRange));

    private static decimal? LowerBound(MatchCriterion criterion) => criterion.Operator == MatchCriterionOperator.LessThan ? null : criterion.Minimum;

    private static decimal? UpperBound(MatchCriterion criterion) => criterion.Operator == MatchCriterionOperator.GreaterThan ? null : criterion.Maximum;

    private static decimal? DistanceOutside(decimal value, decimal? minimum, decimal? maximum) =>
        minimum is null && maximum is null ? null
        : minimum is { } low && value < low ? low - value
        : maximum is { } high && value > high ? value - high
        : 0m;
}
