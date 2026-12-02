using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberNumberSequence : AuditableEntity
{
    private MemberNumberSequence()
    {
    }

    public Guid? TenantId { get; private set; }

    public Guid? BranchId { get; private set; }

    public string Prefix { get; private set; } = string.Empty;

    public long CurrentValue { get; private set; }

    public int NumberLength { get; private set; }

    public SequenceResetPeriod ResetPeriod { get; private set; }

    public DateTimeOffset? LastResetOn { get; private set; }

    public bool IsActive { get; private set; }

    public static MemberNumberSequence Create(Guid? tenantId, Guid? branchId, string prefix, int numberLength, SequenceResetPeriod resetPeriod)
    {
        var sequence = new MemberNumberSequence { TenantId = tenantId, BranchId = branchId, IsActive = true };
        sequence.Configure(prefix, numberLength, resetPeriod);
        return sequence;
    }

    public void Configure(string prefix, int numberLength, SequenceResetPeriod resetPeriod)
    {
        if (string.IsNullOrWhiteSpace(prefix) || !MemberNumberFormatter.IsValidLength(numberLength)) throw RecordErrors.SequenceInvalid();
        Prefix = prefix.Trim().ToUpperInvariant();
        NumberLength = numberLength;
        ResetPeriod = resetPeriod;
    }

    public void ChangeActive(bool isActive) => IsActive = isActive;

    public string Format(long value, DateTimeOffset now) => MemberNumberFormatter.Format(Prefix, value, NumberLength, ResetPeriod, now);
}
