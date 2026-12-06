using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Tenancy;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Events;
using Matrimony.Tenant.Domain.Rules;
using Matrimony.Tenant.Domain.Values;

namespace Matrimony.Tenant.Domain.Entities;

public sealed class BureauTenant : AuditableEntity
{
    private BureauTenant()
    {
    }

    public string Code { get; private set; } = string.Empty;

    public string LegalName { get; private set; } = string.Empty;

    public string DisplayName { get; private set; } = string.Empty;

    public string City { get; private set; } = string.Empty;

    public TenantType TenantType { get; private set; }

    public BureauTenantStatus Status { get; private set; }

    public string CountryCode { get; private set; } = string.Empty;

    public string DefaultCurrency { get; private set; } = string.Empty;

    public string DefaultTimeZone { get; private set; } = string.Empty;

    public string DefaultCulture { get; private set; } = string.Empty;

    public string? PrimaryContactName { get; private set; }

    public string? PrimaryContactEmail { get; private set; }

    public string? PrimaryContactPhone { get; private set; }

    public string? RegistrationReference { get; private set; }

    public DateTimeOffset? ActivatedOn { get; private set; }

    public DateTimeOffset? SuspendedOn { get; private set; }

    public DateTimeOffset? ClosureRequestedOn { get; private set; }

    public DateTimeOffset? ClosedOn { get; private set; }

    public byte[]? RowVersion { get; private set; }

    public bool IsActive => Status == BureauTenantStatus.Active;

    public bool IsOperational => TenantLifecycle.IsOperational(Status);

    public static BureauTenant Provision(string code, TenantType tenantType, TenantDetails details, DateTimeOffset now)
    {
        var tenant = new BureauTenant { Code = TenantCodeRules.Normalize(code), TenantType = tenantType, Status = BureauTenantStatus.Provisioning };
        tenant.ApplyDetails(TenantDetailsRules.Validate(details));
        tenant.Raise(new TenantDomainEvent(TenantEventTypes.TenantCreated, tenant.Id, tenant.DescribeEvent(null), now));
        return tenant;
    }

    public TenantDetails ReadDetails() =>
        new(LegalName, DisplayName, City, CountryCode, DefaultCurrency, DefaultTimeZone, DefaultCulture, PrimaryContactName, PrimaryContactEmail, PrimaryContactPhone, RegistrationReference);

    public IReadOnlyList<string> UpdateDetails(TenantDetails details, DateTimeOffset now)
    {
        EnsureNotClosed();
        var validated = TenantDetailsRules.Validate(details);
        var changed = TenantDetailsRules.ListChangedFields(ReadDetails(), validated);
        ApplyDetails(validated);
        RaiseUpdated(changed, now);
        return changed;
    }

    public StatusChange Apply(TenantLifecycleAction action, string? reason, DateTimeOffset now)
    {
        var from = Status;
        var transition = TenantLifecycle.Resolve(Status, action, reason);
        Status = transition.To;
        StampLifecycle(action, now);
        Raise(new TenantDomainEvent(transition.EventType, Id, DescribeEvent(from), now));
        return new StatusChange(from, Status, action.ToString());
    }

    private void EnsureNotClosed()
    {
        if (Status == BureauTenantStatus.Closed) throw TenantErrors.Closed();
    }

    private void RaiseUpdated(IReadOnlyList<string> changed, DateTimeOffset now)
    {
        if (changed.Count > 0) Raise(new TenantDomainEvent(TenantEventTypes.TenantUpdated, Id, new Dictionary<string, string?> { ["fields"] = string.Join(",", changed) }, now));
    }

    private void ApplyDetails(TenantDetails details) =>
        (LegalName, DisplayName, City, CountryCode, DefaultCurrency, DefaultTimeZone, DefaultCulture, PrimaryContactName, PrimaryContactEmail, PrimaryContactPhone, RegistrationReference) =
        (details.LegalName, details.DisplayName, details.City, details.CountryCode, details.DefaultCurrency, details.DefaultTimeZone, details.DefaultCulture, details.PrimaryContactName, details.PrimaryContactEmail, details.PrimaryContactPhone, details.RegistrationReference);

    private void StampLifecycle(TenantLifecycleAction action, DateTimeOffset now) =>
        (ActivatedOn, SuspendedOn, ClosureRequestedOn, ClosedOn) = action switch
        {
            TenantLifecycleAction.Activate => (now, SuspendedOn, ClosureRequestedOn, ClosedOn),
            TenantLifecycleAction.Suspend => (ActivatedOn, now, ClosureRequestedOn, ClosedOn),
            TenantLifecycleAction.Reactivate => (ActivatedOn, (DateTimeOffset?)null, ClosureRequestedOn, ClosedOn),
            TenantLifecycleAction.RequestClosure => (ActivatedOn, SuspendedOn, now, ClosedOn),
            _ => (ActivatedOn, SuspendedOn, ClosureRequestedOn, now)
        };

    private Dictionary<string, string?> DescribeEvent(BureauTenantStatus? from) => new()
    {
        ["code"] = Code,
        ["tenantType"] = TenantType.ToString(),
        ["fromStatus"] = from?.ToString(),
        ["status"] = Status.ToString()
    };
}
