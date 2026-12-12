using Microsoft.EntityFrameworkCore;

namespace Matrimony.History.Tests.Fakes;

public sealed class TrackedAccountContext() : DbContext(new DbContextOptionsBuilder<TrackedAccountContext>().UseSqlServer("Server=unused;Database=unused").Options)
{
    public DbSet<TrackedAccount> Accounts => Set<TrackedAccount>();
}
