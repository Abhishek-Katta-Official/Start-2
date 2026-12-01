using Matrimony.Admin.Domain.Entities;
using Matrimony.Admin.Domain.Repositories;
using Matrimony.Admin.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Admin.Infrastructure.Repositories;

public sealed class ConfigurationDocumentRepository(AdminDbContext context) : IConfigurationDocumentRepository
{
    public ConfigurationDocument Add(ConfigurationDocument document) => context.ConfigurationDocuments.Add(document).Entity;

    public Task<ConfigurationDocument?> FindAsync(string area, string key, CancellationToken cancellationToken) =>
        context.ConfigurationDocuments.FirstOrDefaultAsync(document => document.Area == area && document.Key == key, cancellationToken);

    public async Task<IReadOnlyList<ConfigurationDocument>> ListAsync(CancellationToken cancellationToken) =>
        await context.ConfigurationDocuments.AsNoTracking().OrderBy(document => document.Area).ThenBy(document => document.Key).ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
