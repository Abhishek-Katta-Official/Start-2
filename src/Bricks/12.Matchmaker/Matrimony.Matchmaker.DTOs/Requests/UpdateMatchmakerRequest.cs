namespace Matrimony.Matchmaker.DTOs.Requests;

public sealed record UpdateMatchmakerRequest(string? DisplayName, string? Languages, int YearsOfExperience, int ExpectedRevision);
