using Matrimony.SharedKernel;
using Matrimony.SharedKernel.History;

namespace Matrimony.History.Tests.Fakes;

public sealed class TrackedAccount : AuditableEntity, IChangeTracked
{
    public string DisplayName { get; set; } = "Asha";

    public DateTimeOffset? LastSignInOn { get; set; }

    public DateTimeOffset? LastActiveOn { get; set; }

    public Guid HistorySubjectUserId => Id;
}
