using Matrimony.Admin.Domain.Entities;
using Matrimony.Admin.Domain.Repositories;
using Matrimony.SharedKernel;

namespace Matrimony.Admin.BusinessLogicServices.Helpers;

public static class FieldChangeRecordRepositoryExtensions
{
    public static async Task<FieldChangeRecord> RequireAsync(this IFieldChangeRecordRepository repository, Guid id, CancellationToken cancellationToken) =>
        await repository.FindAsync(id, cancellationToken) ?? throw new BusinessRuleException("history.not_found", "That change was not found.");
}
