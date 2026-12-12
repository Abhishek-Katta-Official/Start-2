using Matrimony.Payment.Domain.Enums;

namespace Matrimony.Payment.Domain.Values;

public sealed record OfflinePaymentDetails(OfflinePaymentMethod Method, string Reference, long AmountMinorUnits, DateTimeOffset ReceivedOn, string? Note);
