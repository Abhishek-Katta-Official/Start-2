namespace Matrimony.Identity.DTOs.Responses;

public sealed record EffectivePermissionsResponse(IReadOnlyList<string> PermissionCodes, IReadOnlyList<EffectiveGrantResponse> Grants, IReadOnlyList<string> DeniedCodes);
