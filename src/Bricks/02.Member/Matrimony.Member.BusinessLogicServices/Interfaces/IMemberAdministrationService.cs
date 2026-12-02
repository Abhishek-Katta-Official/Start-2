using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Interfaces;

public interface IMemberAdministrationService
{
    Task<IReadOnlyList<MemberSourceResponse>> ListSourcesAsync(CancellationToken cancellationToken);

    Task<MemberSourceResponse> CreateSourceAsync(SaveSourceRequest request, CancellationToken cancellationToken);

    Task<MemberSourceResponse> UpdateSourceAsync(Guid sourceId, SaveSourceRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberTagResponse>> ListTagsAsync(CancellationToken cancellationToken);

    Task<MemberTagResponse> CreateTagAsync(SaveTagRequest request, CancellationToken cancellationToken);

    Task<MemberTagResponse> UpdateTagAsync(Guid tagId, SaveTagRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberNumberSequenceResponse>> ListSequencesAsync(Guid actorUserId, CancellationToken cancellationToken);

    Task<MemberNumberSequenceResponse> SaveSequenceAsync(Guid actorUserId, Guid? sequenceId, SaveSequenceRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberFieldConfigurationResponse>> ReadFieldConfigurationAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberFieldSettingResponse>> ListFieldSettingsAsync(string scope, Guid? scopeId, CancellationToken cancellationToken);

    Task<IReadOnlyList<MemberFieldSettingResponse>> SaveFieldSettingsAsync(Guid actorUserId, SaveFieldSettingsRequest request, CancellationToken cancellationToken);
}
