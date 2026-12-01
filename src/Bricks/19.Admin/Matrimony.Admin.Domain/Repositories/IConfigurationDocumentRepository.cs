using Matrimony.Admin.Domain.Entities;

namespace Matrimony.Admin.Domain.Repositories;

public interface IConfigurationDocumentRepository
{
    ConfigurationDocument Add(ConfigurationDocument document);

    Task<ConfigurationDocument?> FindAsync(string area, string key, CancellationToken cancellationToken);

    Task<IReadOnlyList<ConfigurationDocument>> ListAsync(CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
