using Matrimony.Chat.DTOs.Responses;

namespace Matrimony.Chat.BusinessLogicServices.Interfaces;

public interface IChatMessageService
{
    Task<ChatMessageResponse> CreateAsync(CancellationToken cancellationToken);

    Task<ChatMessageResponse?> FindAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<ChatMessageResponse>> ListAsync(CancellationToken cancellationToken);

    Task<ChatMessageStatisticsResponse> CalculateStatisticsAsync(CancellationToken cancellationToken);
}
