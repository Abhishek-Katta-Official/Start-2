using Matrimony.Chat.BusinessLogicServices.Interfaces;
using Matrimony.Chat.BusinessLogicServices.Mappers;
using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Enums;
using Matrimony.Chat.Domain.Repositories;
using Matrimony.Chat.DTOs.Responses;
using Matrimony.Chat.Models.ValueObjects;

namespace Matrimony.Chat.BusinessLogicServices.Services;

public sealed class ChatMessageService(IChatMessageRepository repository) : IChatMessageService
{
    public async Task<ChatMessageResponse> CreateAsync(CancellationToken cancellationToken)
    {
        var entity = ChatMessage.Create();
        await repository.AddAsync(entity, cancellationToken);
        return entity.MapToResponse();
    }

    public async Task<ChatMessageResponse?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(id, cancellationToken);
        return entity?.MapToResponse();
    }

    public async Task<IReadOnlyList<ChatMessageResponse>> ListAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        return entities.Select(entity => entity.MapToResponse()).ToList();
    }

    public async Task<ChatMessageStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken)
    {
        var entities = await repository.ListAsync(cancellationToken);
        var statistics = new ChatMessageStatistics(
            entities.Count,
            entities.Count(entity => entity.Status == ChatMessageStatus.Active),
            entities.Count(entity => entity.Status == ChatMessageStatus.Archived));
        return statistics.MapToResponse();
    }
}
