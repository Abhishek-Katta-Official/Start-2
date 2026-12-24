namespace Matrimony.Matchmaker.DTOs.Requests;

public sealed record RecordPermissionRequest(IReadOnlyList<string>? Actions, int Days, string? Method, string? Note);
