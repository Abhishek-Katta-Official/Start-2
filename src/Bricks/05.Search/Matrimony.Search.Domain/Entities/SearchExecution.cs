using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Search.Domain.Entities;

public sealed class SearchExecution : AuditableEntity
{
    private SearchExecution()
    {
    }

    public Guid RequestedByUserId { get; private set; }

    public Guid? MemberUserId { get; private set; }

    public SearchActorKind ActorKind { get; private set; }

    public SearchMode Mode { get; private set; }

    public SearchSource Source { get; private set; }

    public Guid? SavedSearchId { get; private set; }

    public int? PreferenceVersionNumber { get; private set; }

    public string ConfigurationVersion { get; private set; } = string.Empty;

    public List<SearchFilter> Filters { get; private set; } = [];

    public SearchSort Sort { get; private set; }

    public int Page { get; private set; }

    public int PageSize { get; private set; }

    public SearchExecutionStatus Status { get; private set; }

    public int ResultCount { get; private set; }

    public int DurationMs { get; private set; }

    public DateTimeOffset ExecutedOn { get; private set; }

    public bool IsHiddenFromHistory { get; private set; }

    public static SearchExecution Record(SearchExecutionEntry entry) => new()
    {
        RequestedByUserId = entry.Context.ActorUserId,
        MemberUserId = entry.Context.MemberUserId,
        ActorKind = entry.Context.ActorKind,
        Mode = entry.Mode,
        Source = entry.Source,
        SavedSearchId = entry.SavedSearchId,
        PreferenceVersionNumber = entry.Plan.PreferenceVersionNumber,
        ConfigurationVersion = entry.ConfigurationVersion,
        Filters = [.. entry.Plan.Filters],
        Sort = entry.Sort,
        Page = entry.Paging.Page,
        PageSize = entry.Paging.PageSize,
        Status = SearchExecutionStatus.Completed,
        ResultCount = entry.ResultCount,
        DurationMs = entry.DurationMs,
        ExecutedOn = entry.ExecutedOn,
    };

    public void HideFromHistory() => IsHiddenFromHistory = true;
}
