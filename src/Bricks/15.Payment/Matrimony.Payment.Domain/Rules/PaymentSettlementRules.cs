using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Values;

namespace Matrimony.Payment.Domain.Rules;

public static class PaymentSettlementRules
{
    public const string OfflineGateway = "Offline";

    public static readonly TimeSpan OfflineConfirmationWindow = TimeSpan.FromDays(7);

    public const int MaximumReasonLength = 500;

    public static bool IsRefundable(PaymentOrderStatus status) => status is PaymentOrderStatus.Captured or PaymentOrderStatus.PartiallyRefunded;

    public static void EnsureValid(RefundOpening opening)
    {
        if (opening.AmountMinorUnits <= 0) throw PaymentErrors.Invalid("invalid_amount", "A refund amount must be more than zero, in minor units.");
        if (string.IsNullOrWhiteSpace(opening.Reason) || opening.Reason.Length > MaximumReasonLength) throw PaymentErrors.Invalid("reason_required", $"Give a reason of at most {MaximumReasonLength} characters.");
    }

    public static void EnsureValid(OfflinePaymentDetails details, long orderAmountMinorUnits, DateTimeOffset now)
    {
        if (details.AmountMinorUnits != orderAmountMinorUnits) throw PaymentErrors.Invalid("amount_mismatch", "The amount received must equal the order amount.");
        if (string.IsNullOrWhiteSpace(details.Reference) || details.Reference.Length > 100) throw PaymentErrors.Invalid("reference_required", "Give the receipt, cheque or transaction reference (at most 100 characters).");
        if (details.ReceivedOn > now) throw PaymentErrors.Invalid("invalid_received_on", "The payment can't be received in the future.");
    }

    public static void EnsureDifferentPerson(Guid requestedByUserId, Guid decidedByUserId)
    {
        if (requestedByUserId == decidedByUserId) throw PaymentErrors.SamePerson();
    }

    public static bool IsWithin(PaymentScope scope, Guid? tenantId, Guid? branchId) =>
        scope.IsPlatformWide || (tenantId is { } tenant && scope.TenantIds.Contains(tenant) && (scope.BranchIds.Count == 0 || (branchId is { } branch && scope.BranchIds.Contains(branch))));
}
