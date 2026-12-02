namespace Matrimony.SharedKernel.Matching;

public sealed record MatchPreferenceExclusion(string FieldCode, IReadOnlyList<string> Values);
