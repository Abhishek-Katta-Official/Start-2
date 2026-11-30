using Matrimony.Payment.BusinessLogicServices.Interfaces;
using Matrimony.Payment.BusinessLogicServices.Mappers;
using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.Domain.Enums;
using Matrimony.Payment.Domain.Repositories;
using Matrimony.Payment.DTOs.Responses;
using Matrimony.Payment.Models.ValueObjects;

namespace Matrimony.Payment.BusinessLogicServices.Services;

public sealed class PaymentTransactionService(IPaymentTransactionRepository repository) : IPaymentTransactionService
{
    public async Task<PaymentTransactionResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = PaymentTransaction.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<PaymentTransactionResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<PaymentTransactionResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<PaymentTransactionStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new PaymentTransactionStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == PaymentTransactionStatus.Active),
            entities.Count(entity => entity.Status == PaymentTransactionStatus.Archived));
        return statistics.MapToResponse();
    }
}
