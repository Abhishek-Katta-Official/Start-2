using Matrimony.Search.Domain.Enums;

namespace Matrimony.Search.Domain.Values;

public sealed record SavedSearchDefinition(string Name, string? Description, SearchMode Mode, IReadOnlyList<SearchFilter> Filters, SearchSort Sort, AlertFrequency AlertFrequency, bool ExcludesContacted = true);
