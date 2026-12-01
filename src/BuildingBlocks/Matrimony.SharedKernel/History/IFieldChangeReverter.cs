namespace Matrimony.SharedKernel.History;

public interface IFieldChangeReverter
{
    Task RevertAsync(FieldChange change, CancellationToken cancellationToken);
}
