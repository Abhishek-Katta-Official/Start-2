using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Enums;
using Matrimony.Chat.Domain.Repositories;
using Matrimony.Chat.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Chat.Infrastructure.Repositories;

public sealed class ConversationRepository(ChatDbContext context) : IConversationRepository
{
    public void Add(Conversation conversation) => context.Conversations.Add(conversation);

    public void AddPreference(ConversationPreference preference) => context.ConversationPreferences.Add(preference);

    public void AddHistory(ConversationStatusHistory history) => context.ConversationStatusHistory.Add(history);

    public void AddReportReference(ChatReportReference reference) => context.ChatReportReferences.Add(reference);

    public Task<Conversation?> FindAsync(Guid conversationId, CancellationToken cancellationToken) =>
        context.Conversations.FirstOrDefaultAsync(conversation => conversation.Id == conversationId, cancellationToken);

    public Task<Conversation?> FindOpenByPairAsync(Guid firstMemberUserId, Guid secondMemberUserId, CancellationToken cancellationToken) =>
        context.Conversations.FirstOrDefaultAsync(
            conversation => conversation.Status != ConversationStatus.Closed
                && (conversation.MemberAUserId == firstMemberUserId && conversation.MemberBUserId == secondMemberUserId || conversation.MemberAUserId == secondMemberUserId && conversation.MemberBUserId == firstMemberUserId),
            cancellationToken);

    public async Task<IReadOnlyList<Conversation>> ListForMemberAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await context.Conversations.AsNoTracking()
            .Where(conversation => conversation.MemberAUserId == memberUserId || conversation.MemberBUserId == memberUserId)
            .OrderByDescending(conversation => conversation.LastMessageOn ?? conversation.OpenedOn)
            .ToListAsync(cancellationToken);

    public Task<ConversationPreference?> FindPreferenceAsync(Guid conversationId, Guid memberUserId, CancellationToken cancellationToken) =>
        context.ConversationPreferences.FirstOrDefaultAsync(preference => preference.ConversationId == conversationId && preference.MemberUserId == memberUserId, cancellationToken);

    public async Task<IReadOnlyList<ConversationPreference>> ListPreferencesForConversationAsync(Guid conversationId, CancellationToken cancellationToken) =>
        await context.ConversationPreferences.Where(preference => preference.ConversationId == conversationId).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ConversationPreference>> ListPreferencesAcrossConversationsOfAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await context.ConversationPreferences.AsNoTracking()
            .Where(preference => context.Conversations.Any(conversation => conversation.Id == preference.ConversationId && (conversation.MemberAUserId == memberUserId || conversation.MemberBUserId == memberUserId)))
            .ToListAsync(cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken) => context.Conversations.CountAsync(cancellationToken);
}
