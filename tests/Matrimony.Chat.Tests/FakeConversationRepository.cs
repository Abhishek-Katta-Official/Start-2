using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Repositories;

namespace Matrimony.Chat.Tests;

public sealed class FakeConversationRepository(Conversation? conversation, ConversationPreference? preference) : IConversationRepository
{
    public void Add(Conversation added) { }

    public void AddPreference(ConversationPreference added) { }

    public void AddHistory(ConversationStatusHistory history) { }

    public void AddReportReference(ChatReportReference reference) { }

    public Task<Conversation?> FindAsync(Guid conversationId, CancellationToken cancellationToken) => Task.FromResult(conversation);

    public Task<Conversation?> FindOpenByPairAsync(Guid firstMemberUserId, Guid secondMemberUserId, CancellationToken cancellationToken) => Task.FromResult(conversation);

    public Task<IReadOnlyList<Conversation>> ListForMemberAsync(Guid memberUserId, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<Conversation>>([]);

    public Task<ConversationPreference?> FindPreferenceAsync(Guid conversationId, Guid memberUserId, CancellationToken cancellationToken) => Task.FromResult(preference);

    public Task<IReadOnlyList<ConversationPreference>> ListPreferencesForConversationAsync(Guid conversationId, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ConversationPreference>>([]);

    public Task<IReadOnlyList<ConversationPreference>> ListPreferencesAcrossConversationsOfAsync(Guid memberUserId, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ConversationPreference>>([]);

    public Task<int> CountAsync(CancellationToken cancellationToken) => Task.FromResult(0);
}
