using Matrimony.Admin.Domain.Entities;
using Matrimony.Admin.Domain.Repositories;
using Matrimony.Admin.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Admin.BusinessLogicServices.Helpers;

public static class AdminRepositoryExtensions
{
    public static async Task<ConfigurationDocument> FindOrCreateAsync(this IConfigurationDocumentRepository repository, string area, string key, CancellationToken cancellationToken) =>
        await repository.FindAsync(ConfigurationRules.RequireArea(area), key.ToLowerInvariant(), cancellationToken) ?? repository.Add(ConfigurationDocument.Create(area, key));

    public static async Task<ConfigurationDocument> RequireAsync(this IConfigurationDocumentRepository repository, string area, string key, CancellationToken cancellationToken) =>
        await repository.FindAsync(area, key.ToLowerInvariant(), cancellationToken) ?? throw new BusinessRuleException("configuration.not_found", "That configuration has not been saved yet.");

    public static async Task<BackOfficeCase> RequireAsync(this IBackOfficeCaseRepository repository, Guid id, CancellationToken cancellationToken) =>
        await repository.FindAsync(id, cancellationToken) ?? throw new BusinessRuleException("back_office.not_found", "That case was not found.");
}
