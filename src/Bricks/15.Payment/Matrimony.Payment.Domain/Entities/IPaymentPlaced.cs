namespace Matrimony.Payment.Domain.Entities;

public interface IPaymentPlaced
{
    Guid? TenantId { get; }

    Guid? BranchId { get; }
}
