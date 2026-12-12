using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Search.Domain.Entities;

public sealed class SavedSearch : AuditableEntity
{
    private SavedSearch()
    {
    }

    public Guid OwnerUserId { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public SearchMode Mode { get; private set; }

    public List<SearchFilter> Filters { get; private set; } = [];

    public SearchSort Sort { get; private set; }

    public AlertFrequency AlertFrequency { get; private set; }

    public SavedSearchStatus Status { get; private set; }

    public DateTimeOffset? LastExecutedOn { get; private set; }

    public int? LastResultCount { get; private set; }

    public int? LastPreferenceVersion { get; private set; }

    public DateTimeOffset? LastAlertedOn { get; private set; }

    public List<Guid> KnownCandidateIds { get; private set; } = [];

    public bool ExcludeContacted { get; private set; } = true;

    public bool IsOpen => Status != SavedSearchStatus.Archived;

    public static SavedSearch Create(Guid ownerUserId, Guid createdByUserId, SavedSearchDefinition definition)
    {
        var savedSearch = new SavedSearch { OwnerUserId = ownerUserId, CreatedByUserId = createdByUserId, Status = SavedSearchStatus.Active };
        savedSearch.Change(definition);
        return savedSearch;
    }

    public void Change(SavedSearchDefinition definition)
    {
        SavedSearchRules.EnsureValid(definition);
        (Name, Description, Mode, Filters, Sort, AlertFrequency, ExcludeContacted) =
            (definition.Name.Trim(), definition.Description?.Trim(), definition.Mode, [.. definition.Filters], definition.Sort, definition.AlertFrequency, definition.ExcludesContacted);
    }

    public void Pause() => Status = SavedSearchRules.RequireTransition(Status, SavedSearchStatus.Paused);

    public void Resume() => Status = SavedSearchRules.RequireTransition(Status, SavedSearchStatus.Active);

    public void Archive() => Status = SavedSearchStatus.Archived;

    public void RecordExecution(int resultCount, int? preferenceVersion, DateTimeOffset now) =>
        (LastExecutedOn, LastResultCount, LastPreferenceVersion) = (now, resultCount, preferenceVersion ?? LastPreferenceVersion);

    public void RecordAlert(IReadOnlyList<Guid> candidateIds, DateTimeOffset now) =>
        (KnownCandidateIds, LastAlertedOn) = ([.. candidateIds.Take(SavedSearchRules.MaximumKnownCandidates)], now);
}
