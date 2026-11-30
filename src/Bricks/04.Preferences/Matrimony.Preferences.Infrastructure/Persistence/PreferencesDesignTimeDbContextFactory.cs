using Matrimony.DataLayer;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Preferences.Infrastructure.Persistence;

public sealed class PreferencesDesignTimeDbContextFactory : BrickDesignTimeDbContextFactory<PreferencesDbContext>
{
    protected override string Schema => PreferencesDbContext.SchemaName;

    protected override PreferencesDbContext CreateContext(DbContextOptions<PreferencesDbContext> options) =>
        new(options, new PlatformTenantContext());
}
