using Matrimony.Chat.Domain.Entities;
using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Chat.Infrastructure.Persistence;

public sealed class ChatDbContext(DbContextOptions<ChatDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "communication";

    public const string ConversationNumberSequence = "ConversationNumbers";

    protected override string Schema => SchemaName;

    public DbSet<Conversation> Conversations => Set<Conversation>();

    public DbSet<ConversationPreference> ConversationPreferences => Set<ConversationPreference>();

    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    public DbSet<ConversationStatusHistory> ConversationStatusHistory => Set<ConversationStatusHistory>();

    public DbSet<ChatReportReference> ChatReportReferences => Set<ChatReportReference>();

    public DbSet<ChatOutboxMessage> ChatOutboxMessages => Set<ChatOutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasSequence<long>(ConversationNumberSequence, SchemaName).StartsAt(1).IncrementsBy(1);
    }
}
