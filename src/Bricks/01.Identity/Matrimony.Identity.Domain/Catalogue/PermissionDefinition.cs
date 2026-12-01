namespace Matrimony.Identity.Domain.Catalogue;

public sealed record PermissionDefinition(string Code, string Name, string Description, bool IsHighPrivilege = false)
{
    public string ModuleCode => Code.Split('.')[0];

    public string Resource => Code.Split('.')[1];

    public string Action => Code.Split('.')[2];

    public Guid Id => DeterministicId.From("permission", Code);
}
