namespace Matrimony.Profile.DTOs.Responses;

public sealed record SectionCompletionResponse(string Section, int Weight, int Percent, IReadOnlyList<string> MissingFieldCodes);
