using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Rules;
using Matrimony.Payment.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Payment.Domain.Entities;

public sealed class OfflinePayment : AuditableEntity, IPaymentPlaced
{
    private OfflinePayment()
    {
    }

    public Guid PaymentOrderId { get; private set; }

    public OfflinePaymentMethod Method { get; private set; }

    public string Reference { get; private set; } = string.Empty;

    public long AmountMinorUnits { get; private set; }

    public string Currency { get; private set; } = string.Empty;

    public DateTimeOffset ReceivedOn { get; private set; }

    public string? Note { get; private set; }

    public OfflinePaymentStatus Status { get; private set; }

    public Guid RecordedByUserId { get; private set; }

    public Guid? DecidedByUserId { get; private set; }

    public DateTimeOffset? DecidedOn { get; private set; }

    public string? DecisionNote { get; private set; }

    public Guid? TenantId { get; private set; }

    public Guid? BranchId { get; private set; }

    public string PaymentReference => $"OFFLINE-{Method}-{Reference}".ToUpperInvariant();

    public static OfflinePayment Record(PaymentOrder order, OfflinePaymentDetails details, Guid recordedByUserId, DateTimeOffset now)
    {
        PaymentSettlementRules.EnsureValid(details, order.AmountMinorUnits, now);
        order.AwaitOfflinePayment(now);
        return new OfflinePayment
        {
            PaymentOrderId = order.Id, Method = details.Method, Reference = details.Reference.Trim(), AmountMinorUnits = details.AmountMinorUnits, Currency = order.Currency,
            ReceivedOn = details.ReceivedOn, Note = details.Note?.Trim(), Status = OfflinePaymentStatus.Recorded, RecordedByUserId = recordedByUserId, TenantId = order.TenantId, BranchId = order.BranchId,
        };
    }

    public void Confirm(Guid decidedByUserId, string? note, DateTimeOffset now) => Decide(OfflinePaymentStatus.Confirmed, decidedByUserId, note, now);

    public void Reject(Guid decidedByUserId, string? note, DateTimeOffset now) => Decide(OfflinePaymentStatus.Rejected, decidedByUserId, note, now);

    private void Decide(OfflinePaymentStatus decision, Guid decidedByUserId, string? note, DateTimeOffset now)
    {
        if (Status != OfflinePaymentStatus.Recorded) throw PaymentErrors.InvalidTransition(Status.ToString(), decision.ToString());
        PaymentSettlementRules.EnsureDifferentPerson(RecordedByUserId, decidedByUserId);
        (Status, DecidedByUserId, DecisionNote, DecidedOn) = (decision, decidedByUserId, note?.Trim(), now);
    }
}
