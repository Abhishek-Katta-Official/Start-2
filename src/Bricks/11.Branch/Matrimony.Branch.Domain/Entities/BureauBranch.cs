using Matrimony.Branch.Domain.Enums;
using Matrimony.Branch.Domain.Rules;
using Matrimony.Branch.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Branch.Domain.Entities;

public sealed class BureauBranch : AuditableEntity, ITenantScoped
{
    private BureauBranch()
    {
    }

    public Guid TenantId { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public BranchKind Kind { get; private set; } = BranchKind.Local;

    public string City { get; private set; } = string.Empty;

    public string Address { get; private set; } = string.Empty;

    public string PhoneNumber { get; private set; } = string.Empty;

    public string? Email { get; private set; }

    public string TimeZoneId { get; private set; } = BranchDetailsRules.DefaultTimeZone;

    public BureauBranchStatus Status { get; private set; }

    public DateTimeOffset? OpenedOn { get; private set; }

    public DateTimeOffset? ClosedOn { get; private set; }

    public int Revision { get; private set; } = 1;

    public bool IsActive => Status == BureauBranchStatus.Active;

    public static BureauBranch OpenDefault(Guid tenantId, string name, string city, DateTimeOffset now) => new()
    {
        TenantId = tenantId,
        Code = "MAIN",
        Name = name.Trim(),
        Kind = BranchKind.HeadOffice,
        City = city.Trim(),
        Status = BureauBranchStatus.Active,
        OpenedOn = now
    };

    public static BureauBranch Draft(Guid tenantId, string code, BranchDetails details)
    {
        var branch = new BureauBranch { TenantId = tenantId, Code = code, Status = BureauBranchStatus.Draft };
        branch.Describe(details);
        return branch;
    }

    public void ChangeDetails(BranchDetails details)
    {
        if (Status == BureauBranchStatus.Closed) throw BranchErrors.InvalidTransition("closed", "changed");
        Describe(details);
        Revision++;
    }

    public void MarkHoursChanged()
    {
        if (Status == BureauBranchStatus.Closed) throw BranchErrors.InvalidTransition("closed", "changed");
        Revision++;
    }

    public void Apply(BranchAction action, DateTimeOffset now)
    {
        Status = BranchLifecycle.Resolve(Status, action);
        OpenedOn = Status == BureauBranchStatus.Active ? OpenedOn ?? now : OpenedOn;
        ClosedOn = Status == BureauBranchStatus.Closed ? now : null;
        Revision++;
    }

    public void EnsureRevision(int? expected)
    {
        if (expected != Revision) throw BranchErrors.Conflict();
    }

    private void Describe(BranchDetails details)
    {
        (Name, Kind, City) = (details.Name, details.Kind, details.City);
        (Address, PhoneNumber, Email) = (details.Address, details.PhoneNumber, details.Email);
        TimeZoneId = details.TimeZoneId;
    }
}
