using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.BusinessLogicServices.Helpers;

public sealed class SearchOptionsReader(ICandidateSearchDocumentRepository documents)
{
    public const int MaximumSuggestions = 200;

    public async Task<IReadOnlyList<string>> ListAsync(EffectiveSearchField field, CancellationToken cancellationToken) =>
        field.Definition.HasFixedOptions ? field.Definition.Options ?? []
        : field.Definition.DataType != SearchDataType.Lookup || field.Definition.IsSensitive ? []
        : await documents.ListDistinctValuesAsync(field.Definition, MaximumSuggestions, cancellationToken);
}
