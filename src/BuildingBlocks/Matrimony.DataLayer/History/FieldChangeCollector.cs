using Matrimony.SharedKernel;
using Matrimony.SharedKernel.History;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Matrimony.DataLayer.History;

public static class FieldChangeCollector
{
    private static readonly HashSet<string> IgnoredProperties =
    [
        nameof(Entity.Id), nameof(IAuditable.CreatedOn), nameof(IAuditable.CreatedBy), nameof(IAuditable.UpdatedOn), nameof(IAuditable.UpdatedBy),
        nameof(ISoftDeletable.IsDeleted), nameof(ISoftDeletable.DeletedOn), nameof(ISoftDeletable.DeletedBy), nameof(ITenantScoped.TenantId)
    ];

    public static IReadOnlyList<FieldChange> CollectFieldChanges(this DbContext context, string changedBy, DateTimeOffset changedOn) =>
        context.ChangeTracker.Entries()
            .Where(entry => entry is { State: EntityState.Modified, Entity: IChangeTracked and Entity })
            .SelectMany(entry => entry.ReadChangedValues().Select(value => new FieldChange(
                context.GetType().Name,
                entry.Metadata.ClrType.FullName ?? entry.Metadata.Name,
                ((Entity)entry.Entity).Id,
                ((IChangeTracked)entry.Entity).HistorySubjectUserId,
                value.Field,
                value.OldValue,
                value.NewValue,
                changedBy,
                changedOn)))
            .ToList();

    private static IEnumerable<ChangedValue> ReadChangedValues(this EntityEntry entry) =>
        entry.Properties.Where(IsRecordable).Select(property => property.ToChangedValue(property.Metadata.Name))
            .Concat(entry.ComplexProperties.SelectMany(complex => complex.ReadChangedValues(complex.Metadata.Name)));

    private static IEnumerable<ChangedValue> ReadChangedValues(this ComplexPropertyEntry complex, string path) =>
        complex.Properties.Where(IsRecordable).Select(property => property.ToChangedValue($"{path}.{property.Metadata.Name}"))
            .Concat(complex.ComplexProperties.SelectMany(nested => nested.ReadChangedValues($"{path}.{nested.Metadata.Name}")));

    private static bool IsRecordable(PropertyEntry property) =>
        property.IsModified
        && !IgnoredProperties.Contains(property.Metadata.Name)
        && !property.Metadata.GetValueComparer().Equals(property.OriginalValue, property.CurrentValue);

    private static ChangedValue ToChangedValue(this PropertyEntry property, string field) =>
        new(field, FieldValueFormatter.Format(property.OriginalValue), FieldValueFormatter.Format(property.CurrentValue));
}
