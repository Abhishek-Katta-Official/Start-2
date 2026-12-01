using Matrimony.SharedKernel;
using Matrimony.SharedKernel.History;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.DataLayer.History;

public sealed class FieldChangeReverter(IServiceProvider services, DbContextRegistry registry) : IFieldChangeReverter
{
    public async Task RevertAsync(FieldChange change, CancellationToken cancellationToken)
    {
        var context = ResolveContext(change.Source);
        var entityType = context.Model.FindEntityType(change.EntityName) ?? throw MissingRecord();
        var entity = await context.FindAsync(entityType.ClrType, [change.EntityId], cancellationToken) ?? throw MissingRecord();
        var property = context.Entry(entity).FindFieldProperty(change.Field);
        property.CurrentValue = FieldValueParser.Parse(change.OldValue, property.Metadata.ClrType);
        await context.SaveChangesAsync(cancellationToken);
    }

    private DbContext ResolveContext(string source) =>
        registry.ContextTypes.FirstOrDefault(type => type.Name == source) is { } contextType
            ? (DbContext)services.GetRequiredService(contextType)
            : throw MissingRecord();

    private static BusinessRuleException MissingRecord() =>
        new("history.record_missing", "The changed record no longer exists, so the change can't be reverted.");
}
