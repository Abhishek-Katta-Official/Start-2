using Matrimony.Admin.DTOs.Requests;
using Matrimony.Admin.DTOs.Responses;

namespace Matrimony.Admin.BusinessLogicServices.Interfaces;

public interface IConfigurationService
{
    Task<IReadOnlyList<ConfigurationDocumentResponse>> ListAsync(CancellationToken cancellationToken);

    Task<ConfigurationDocumentResponse?> FindAsync(string area, string key, CancellationToken cancellationToken);

    Task<PublishedConfigurationResponse?> ReadPublishedPortalUiAsync(string portal, CancellationToken cancellationToken);

    Task<ConfigurationDocumentResponse> SaveDraftAsync(string area, string key, SaveConfigurationRequest request, CancellationToken cancellationToken);

    Task<ConfigurationDocumentResponse> PublishAsync(string area, string key, Guid actorUserId, CancellationToken cancellationToken);

    Task<ConfigurationDocumentResponse> DiscardDraftAsync(string area, string key, CancellationToken cancellationToken);
}
