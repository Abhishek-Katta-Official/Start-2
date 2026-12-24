namespace Matrimony.Matchmaker.DTOs.Requests;

public sealed record GrantPermissionRequest(IReadOnlyList<string>? Actions, int Days);
