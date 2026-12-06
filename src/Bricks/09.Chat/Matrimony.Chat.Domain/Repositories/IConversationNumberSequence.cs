namespace Matrimony.Chat.Domain.Repositories;

public interface IConversationNumberSequence
{
    Task<string> NextAsync(CancellationToken cancellationToken);
}
