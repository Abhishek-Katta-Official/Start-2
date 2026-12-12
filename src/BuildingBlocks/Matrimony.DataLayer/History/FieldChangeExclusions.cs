using Matrimony.SharedKernel;

namespace Matrimony.DataLayer.History;

public static class FieldChangeExclusions
{
    public const string LastSignInOn = "LastSignInOn";

    public const string LastActiveOn = "LastActiveOn";

    private static readonly HashSet<string> ExcludedProperties =
    [
        nameof(Entity.Id), nameof(IAuditable.CreatedOn), nameof(IAuditable.CreatedBy), nameof(IAuditable.UpdatedOn), nameof(IAuditable.UpdatedBy),
        nameof(ISoftDeletable.IsDeleted), nameof(ISoftDeletable.DeletedOn), nameof(ISoftDeletable.DeletedBy), nameof(ITenantScoped.TenantId),
        LastSignInOn, LastActiveOn
    ];

    public static bool IsExcluded(string propertyName) => ExcludedProperties.Contains(propertyName);
}
