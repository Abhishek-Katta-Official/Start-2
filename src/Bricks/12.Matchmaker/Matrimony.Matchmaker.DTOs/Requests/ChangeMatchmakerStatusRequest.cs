namespace Matrimony.Matchmaker.DTOs.Requests;

public sealed record ChangeMatchmakerStatusRequest(string? Reason, int ExpectedRevision);
