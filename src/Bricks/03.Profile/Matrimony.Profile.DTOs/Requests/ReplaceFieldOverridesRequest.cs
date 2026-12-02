namespace Matrimony.Profile.DTOs.Requests;

public sealed record ReplaceFieldOverridesRequest(IReadOnlyList<ProfileFieldOverrideRequest> Fields);
