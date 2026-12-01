using Microsoft.AspNetCore.Authorization;

namespace Matrimony.Identity.Api.Authorization;

public sealed record PermissionRequirement(string PermissionCode) : IAuthorizationRequirement;
