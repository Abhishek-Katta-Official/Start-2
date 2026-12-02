namespace Matrimony.Identity.Domain.Catalogue;

public sealed record PermissionDefinition(string Code, string Name, string Description, bool IsHighPrivilege = false)
{
    public string ModuleCode => Code.Split('.')[0];

    public string Resource => Code.Split('.') is { Length: > 2 } parts ? parts[1] : ModuleCode;

    public string Action => Code.Split('.')[^1];

    public Guid Id => DeterministicId.From("permission", Code);
}
