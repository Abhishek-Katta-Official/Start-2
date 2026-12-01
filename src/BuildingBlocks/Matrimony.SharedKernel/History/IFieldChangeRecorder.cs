namespace Matrimony.SharedKernel.History;

public interface IFieldChangeRecorder
{
    Task RecordAsync(IReadOnlyList<FieldChange> changes, CancellationToken cancellationToken);
}
