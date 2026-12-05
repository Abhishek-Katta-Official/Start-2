namespace Matrimony.Shortlist.DTOs.Responses;

public sealed record ShortlistComparisonRowResponse(string FieldCode, string Label, IReadOnlyList<string> Values);
