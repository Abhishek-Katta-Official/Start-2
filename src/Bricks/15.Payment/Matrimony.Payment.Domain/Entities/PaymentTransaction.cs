using Matrimony.Payment.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Payment.Domain.Entities;

public sealed class PaymentTransaction : Entity
{
    private PaymentTransaction()
    {
    }

    public PaymentTransactionStatus Status { get; private set; }

    public DateTimeOffset CreatedOn { get; private set; }

    public static PaymentTransaction Create() => new()
    {
        Status = PaymentTransactionStatus.Pending,
        CreatedOn = DateTimeOffset.UtcNow
    };

    public void Activate() => Status = PaymentTransactionStatus.Active;

    public void Archive() => Status = PaymentTransactionStatus.Archived;
}
