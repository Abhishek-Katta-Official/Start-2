namespace Matrimony.Matching.Domain.Evaluation;

public sealed record MatchingAlgorithmDefinition(string Version, decimal MinimumCoverage, IReadOnlyList<MatchingFieldDefinition> Fields)
{
    public MatchingFieldDefinition? Find(string fieldCode) =>
        Fields.FirstOrDefault(field => string.Equals(field.FieldCode, fieldCode, StringComparison.OrdinalIgnoreCase));
}
