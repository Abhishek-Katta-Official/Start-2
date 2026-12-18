using Matrimony.Chat.Domain.Entities;

namespace Matrimony.Chat.Domain.Repositories;

public interface IConversationRepository
{
    void Add(Conversation conversation);

    void AddPreference(ConversationPreference preference);

    void AddHistory(ConversationStatusHistory history);

    void AddReportReference(ChatReportReference reference);

    Task<Conversation?> FindAsync(Guid conversationId, CancellationToken cancellationToken);

    Task<Conversation?> FindOpenByPairAsync(Guid firstMemberUserId, Guid secondMemberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Conversation>> ListForMemberAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<ConversationPreference?> FindPreferenceAsync(Guid conversationId, Guid memberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ConversationPreference>> ListPreferencesForConversationAsync(Guid conversationId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ConversationPreference>> ListPreferencesAcrossConversationsOfAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<int> CountAsync(CancellationToken cancellationToken);
}
