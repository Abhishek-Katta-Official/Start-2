namespace Matrimony.Profile.DTOs.Requests;

public sealed record ReorderPhotosRequest(IReadOnlyList<Guid> MediaIds);
