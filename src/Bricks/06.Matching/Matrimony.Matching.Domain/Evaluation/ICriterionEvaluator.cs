namespace Matrimony.Matching.Domain.Evaluation;

public interface ICriterionEvaluator
{
    string EvaluatorType { get; }

    string Version { get; }

    CriterionVerdict Evaluate(CriterionEvaluationContext context);
}
