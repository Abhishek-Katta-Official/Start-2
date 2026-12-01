using Matrimony.Identity.Domain.Enums;

namespace Matrimony.Identity.Domain.Catalogue;

public sealed record RoleDefinition(string Code, string Name, string Description, RoleScope Scope, IReadOnlyList<string> PermissionCodes)
{
    public Guid Id => DeterministicId.From("role", Code);
}
