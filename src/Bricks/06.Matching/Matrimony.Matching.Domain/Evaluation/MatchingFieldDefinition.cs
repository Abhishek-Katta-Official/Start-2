using Matrimony.Matching.Domain.Enums;

namespace Matrimony.Matching.Domain.Evaluation;

public sealed record MatchingFieldDefinition(
    string FieldCode,
    MatchCategory Category,
    string EvaluatorType,
    decimal DefaultWeight,
    decimal PartialTolerance = 0m,
    bool IsEnabled = true,
    bool IsSensitive = false);
