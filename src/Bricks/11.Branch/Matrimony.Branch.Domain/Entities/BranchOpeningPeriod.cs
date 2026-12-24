using Matrimony.Branch.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Branch.Domain.Entities;

public sealed class BranchOpeningPeriod : AuditableEntity
{
    private BranchOpeningPeriod()
    {
    }

    public Guid BranchId { get; private set; }

    public DayOfWeek Day { get; private set; }

    public TimeOnly OpensAt { get; private set; }

    public TimeOnly ClosesAt { get; private set; }

    public static BranchOpeningPeriod Create(Guid branchId, OpeningPeriod period) => new()
    {
        BranchId = branchId,
        Day = period.Day,
        OpensAt = period.OpensAt,
        ClosesAt = period.ClosesAt
    };

    public OpeningPeriod ToPeriod() => new(Day, OpensAt, ClosesAt);
}
