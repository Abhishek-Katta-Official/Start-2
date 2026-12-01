using Matrimony.Admin.Domain.Entities;
using Matrimony.Admin.Domain.Repositories;
using Matrimony.SharedKernel.History;

namespace Matrimony.Admin.BusinessLogicServices.Services;

public sealed class FieldChangeHistoryRecorder(IFieldChangeRecordRepository repository) : IFieldChangeRecorder
{
    public Task RecordAsync(IReadOnlyList<FieldChange> changes, CancellationToken cancellationToken) =>
        repository.AddRangeAsync(changes.Select(FieldChangeRecord.Record), cancellationToken);
}
