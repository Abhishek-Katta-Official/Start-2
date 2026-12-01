using Matrimony.Admin.BusinessLogicServices.Helpers;
using Matrimony.Admin.BusinessLogicServices.Interfaces;
using Matrimony.Admin.BusinessLogicServices.Mappers;
using Matrimony.Admin.Domain.Entities;
using Matrimony.Admin.Domain.Repositories;
using Matrimony.Admin.DTOs.Requests;
using Matrimony.Admin.DTOs.Responses;

namespace Matrimony.Admin.BusinessLogicServices.Services;

public sealed class ConfigurationService(IConfigurationDocumentRepository repository, TimeProvider timeProvider) : IConfigurationService
{
    public async Task<IReadOnlyList<ConfigurationDocumentResponse>> ListAsync(CancellationToken cancellationToken) =>
        (await repository.ListAsync(cancellationToken)).MapToResponses();

    public async Task<ConfigurationDocumentResponse?> FindAsync(string area, string key, CancellationToken cancellationToken) =>
        (await repository.FindAsync(area, key.ToLowerInvariant(), cancellationToken))?.MapToResponse();

    public async Task<PublishedConfigurationResponse?> ReadPublishedPortalUiAsync(string portal, CancellationToken cancellationToken) =>
        (await repository.FindAsync("portal-ui", portal.ToLowerInvariant(), cancellationToken))?.MapToPublished();

    public async Task<ConfigurationDocumentResponse> SaveDraftAsync(string area, string key, SaveConfigurationRequest request, CancellationToken cancellationToken)
    {
        var document = await repository.FindOrCreateAsync(area, key, cancellationToken);
        document.SaveDraft(request.Content.GetRawText(), timeProvider.GetUtcNow());
        return await SaveAsync(document, cancellationToken);
    }

    public async Task<ConfigurationDocumentResponse> PublishAsync(string area, string key, Guid actorUserId, CancellationToken cancellationToken)
    {
        var document = await repository.RequireAsync(area, key, cancellationToken);
        document.Publish(actorUserId, timeProvider.GetUtcNow());
        return await SaveAsync(document, cancellationToken);
    }

    public async Task<ConfigurationDocumentResponse> DiscardDraftAsync(string area, string key, CancellationToken cancellationToken)
    {
        var document = await repository.RequireAsync(area, key, cancellationToken);
        document.DiscardDraft();
        return await SaveAsync(document, cancellationToken);
    }

    private async Task<ConfigurationDocumentResponse> SaveAsync(ConfigurationDocument document, CancellationToken cancellationToken)
    {
        await repository.SaveChangesAsync(cancellationToken);
        return document.MapToResponse();
    }
}
