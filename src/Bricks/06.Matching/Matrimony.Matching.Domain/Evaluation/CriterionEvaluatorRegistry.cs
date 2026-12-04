using Matrimony.Matching.Domain.Enums;
using Matrimony.Matching.Domain.Evaluation.Evaluators;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Domain.Evaluation;

public sealed class CriterionEvaluatorRegistry(IEnumerable<ICriterionEvaluator> evaluators)
{
    private const string NoEvaluatorVersion = "none";

    private readonly IReadOnlyDictionary<string, ICriterionEvaluator> evaluatorsByType =
        evaluators.ToDictionary(evaluator => evaluator.EvaluatorType, StringComparer.OrdinalIgnoreCase);

    public static CriterionEvaluatorRegistry Default { get; } =
        new([new NumericRangeEvaluator(), new LookupEvaluator(), new EducationLevelEvaluator(), new LocationEvaluator()]);

    public CriterionResult Evaluate(MatchCriterion criterion, MatchProfileSnapshot candidate, IReadOnlyList<MatchCriterion> siblings, MatchingAlgorithmDefinition algorithm) =>
        Evaluate(criterion, candidate, siblings, algorithm.Find(criterion.FieldCode));

    private CriterionResult Evaluate(MatchCriterion criterion, MatchProfileSnapshot candidate, IReadOnlyList<MatchCriterion> siblings, MatchingFieldDefinition? field) =>
        field is null || !evaluatorsByType.TryGetValue(field.EvaluatorType, out var evaluator)
            ? CriterionResultFactory.Create(criterion, field, CriterionVerdict.Without(CriterionOutcome.NotEvaluated, ReasonCodes.For(criterion.FieldCode, ReasonCodes.NotInAlgorithm)), NoEvaluatorVersion)
            : CriterionResultFactory.Create(criterion, field, Resolve(evaluator, criterion, candidate, siblings, field), evaluator.Version);

    private static CriterionVerdict Resolve(ICriterionEvaluator evaluator, MatchCriterion criterion, MatchProfileSnapshot candidate, IReadOnlyList<MatchCriterion> siblings, MatchingFieldDefinition field) =>
        Resolve(evaluator, criterion, candidate, siblings, field, CandidateFieldReader.Read(criterion.FieldCode, candidate));

    private static CriterionVerdict Resolve(ICriterionEvaluator evaluator, MatchCriterion criterion, MatchProfileSnapshot candidate, IReadOnlyList<MatchCriterion> siblings, MatchingFieldDefinition field, string? value) =>
        !field.IsEnabled ? CriterionVerdict.Without(CriterionOutcome.NotEvaluated, ReasonCodes.For(criterion.FieldCode, ReasonCodes.FieldDisabled))
        : criterion.Mode == MatchCriterionMode.Informational ? CriterionVerdict.Without(CriterionOutcome.NotEvaluated, ReasonCodes.For(criterion.FieldCode, ReasonCodes.InformationalOnly))
        : DisclosureRules.IsNotDisclosed(value) ? CriterionVerdict.Without(CriterionOutcome.NotDisclosed, ReasonCodes.For(criterion.FieldCode, ReasonCodes.NotDisclosed))
        : value.IsBlank() ? CriterionVerdict.Without(CriterionOutcome.Unknown, ReasonCodes.For(criterion.FieldCode, ReasonCodes.Unknown))
        : evaluator.Evaluate(new CriterionEvaluationContext(criterion, candidate, value!.Trim(), siblings, field)).HardenedFor(criterion.IsHardCondition);
}
