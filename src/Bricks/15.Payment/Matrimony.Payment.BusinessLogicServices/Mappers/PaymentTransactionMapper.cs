using Matrimony.Payment.Domain.Entities;
using Matrimony.Payment.DTOs.Responses;
using Matrimony.Payment.Models.ValueObjects;

namespace Matrimony.Payment.BusinessLogicServices.Mappers;

public static class PaymentTransactionMapper
{
    public static PaymentTransactionResponse MapToResponse(this PaymentTransaction entity) =>
        new(entity.Id, entity.Status.ToString(), entity.CreatedOn);

    public static PaymentTransactionStatisticsResponse MapToResponse(this PaymentTransactionStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
