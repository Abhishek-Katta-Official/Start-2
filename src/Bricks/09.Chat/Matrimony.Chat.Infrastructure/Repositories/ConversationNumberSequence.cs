using Matrimony.Chat.Domain.Repositories;
using Matrimony.Chat.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Chat.Infrastructure.Repositories;

public sealed class ConversationNumberSequence(ChatDbContext context) : IConversationNumberSequence
{
    public async Task<string> NextAsync(CancellationToken cancellationToken) =>
        $"CHT-{(await context.Database
            .SqlQueryRaw<long>($"SELECT NEXT VALUE FOR [{ChatDbContext.SchemaName}].[{ChatDbContext.ConversationNumberSequence}] AS [Value]")
            .ToListAsync(cancellationToken)).Single():D6}";
}
