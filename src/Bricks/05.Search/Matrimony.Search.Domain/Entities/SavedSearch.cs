using Matrimony.Search.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Search.Domain.Entities;

public sealed class SavedSearch : AuditableEntity
{
    private SavedSearch()
    {
    }

    public SavedSearchStatus Status { get; private set; }

    public static SavedSearch Create() => new()
    {
        Status = SavedSearchStatus.Pending
    };

    public void Activate() => Status = SavedSearchStatus.Active;

    public void Archive() => Status = SavedSearchStatus.Archived;
}
