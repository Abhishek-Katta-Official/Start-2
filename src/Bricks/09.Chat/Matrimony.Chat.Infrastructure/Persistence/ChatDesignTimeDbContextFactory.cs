using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Chat.Infrastructure.Persistence;

public sealed class ChatDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<ChatDbContext>
{
    protected override string Schema => ChatDbContext.SchemaName;

    protected override ChatDbContext CreateContext(DbContextOptions<ChatDbContext> options) =>
        new(options, new PlatformTenantContext());
}
