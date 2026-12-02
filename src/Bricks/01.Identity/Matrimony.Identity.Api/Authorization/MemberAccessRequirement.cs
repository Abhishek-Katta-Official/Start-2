using Matrimony.SharedKernel.Members;
using Microsoft.AspNetCore.Authorization;

namespace Matrimony.Identity.Api.Authorization;

public sealed record MemberAccessRequirement(string PermissionCode, MemberAccessArea Area) : IAuthorizationRequirement;
