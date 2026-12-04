namespace Matrimony.Search.DTOs.Responses;

public sealed record SearchFieldOptionsResponse(string FieldCode, IReadOnlyList<string> Options, bool IsFixed);
