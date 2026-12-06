using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Repositories;
using Matrimony.Chat.Domain.Rules;
using Matrimony.Chat.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Chat.Infrastructure.Repositories;

public sealed class ChatUnitOfWork(ChatDbContext context) : IChatUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        var outboxCount = context.ChangeTracker.Entries<ChatOutboxMessage>().Count(entry => entry.State == EntityState.Added);
        await SaveTranslatingConflictsAsync(cancellationToken);
        return outboxCount;
    }

    private async Task SaveTranslatingConflictsAsync(CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw ChatErrors.Conflict("The conversation changed at the same time. Send the message again.");
        }
        catch (DbUpdateException exception) when (exception.InnerException?.Message.Contains("duplicate key", StringComparison.OrdinalIgnoreCase) == true)
        {
            throw ChatErrors.Conflict("This message or conversation already exists. Refresh and try again.");
        }
    }
}
