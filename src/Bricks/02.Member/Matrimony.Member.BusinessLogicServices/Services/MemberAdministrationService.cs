using Matrimony.Member.BusinessLogicServices.Helpers;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.BusinessLogicServices.Mappers;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberAdministrationService(
    IMemberRegistrationRepository registrations,
    IMemberTagRepository tags,
    IMemberNumberSequenceRepository sequences,
    IMemberFieldSettingRepository settings,
    MemberCatalogueWriter catalogue,
    MemberSequenceWriter sequenceWriter,
    MemberFieldConfigurationResolver fieldResolver,
    MemberFieldSettingWriter fieldWriter,
    FieldScopeAuthority fieldAuthority,
    MemberScopeResolver scopes,
    MemberChangeCommitter committer,
    MemberClock clock) : IMemberAdministrationService
{
    public async Task<IReadOnlyList<MemberSourceResponse>> ListSourcesAsync(CancellationToken cancellationToken) =>
        (await registrations.ListSourcesAsync(cancellationToken)).MapToResponses();

    public async Task<MemberSourceResponse> CreateSourceAsync(SaveSourceRequest request, CancellationToken cancellationToken) =>
        await committer.CommitAsync((await catalogue.CreateSourceAsync(request, cancellationToken)).MapToResponse(), cancellationToken);

    public async Task<MemberSourceResponse> UpdateSourceAsync(Guid sourceId, SaveSourceRequest request, CancellationToken cancellationToken) =>
        await committer.CommitAsync((await catalogue.UpdateSourceAsync(sourceId, request, cancellationToken)).MapToResponse(), cancellationToken);

    public async Task<IReadOnlyList<MemberTagResponse>> ListTagsAsync(CancellationToken cancellationToken) =>
        (await tags.ListTagsAsync(cancellationToken)).MapToResponses();

    public async Task<MemberTagResponse> CreateTagAsync(SaveTagRequest request, CancellationToken cancellationToken) =>
        await committer.CommitAsync((await catalogue.CreateTagAsync(request, cancellationToken)).MapToResponse(), cancellationToken);

    public async Task<MemberTagResponse> UpdateTagAsync(Guid tagId, SaveTagRequest request, CancellationToken cancellationToken) =>
        await committer.CommitAsync((await catalogue.UpdateTagAsync(tagId, request, cancellationToken)).MapToResponse(), cancellationToken);

    public async Task<IReadOnlyList<MemberNumberSequenceResponse>> ListSequencesAsync(Guid actorUserId, CancellationToken cancellationToken)
    {
        var scope = await scopes.ReadAsync(actorUserId, cancellationToken);
        var visible = (await sequences.ListAsync(cancellationToken)).Where(sequence => scope.IsPlatformWide || sequence.TenantId is null || scope.CoversBranch(sequence.TenantId.Value, sequence.BranchId));
        return visible.MapToResponses(clock.Now);
    }

    public async Task<MemberNumberSequenceResponse> SaveSequenceAsync(Guid actorUserId, Guid? sequenceId, SaveSequenceRequest request, CancellationToken cancellationToken) =>
        await committer.CommitAsync((await sequenceWriter.SaveAsync(actorUserId, sequenceId, request, cancellationToken)).MapToResponse(clock.Now), cancellationToken);

    public async Task<IReadOnlyList<MemberFieldConfigurationResponse>> ReadFieldConfigurationAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken) =>
        (await fieldResolver.ResolveAsync(tenantId, branchId, cancellationToken)).MapToResponses();

    public async Task<IReadOnlyList<MemberFieldSettingResponse>> ListFieldSettingsAsync(string scope, Guid? scopeId, CancellationToken cancellationToken) =>
        (await settings.ListAsync(EnumReader.Read<ConfigurationScope>(scope, "Scope"), scopeId, cancellationToken)).MapToResponses();

    public async Task<IReadOnlyList<MemberFieldSettingResponse>> SaveFieldSettingsAsync(Guid actorUserId, SaveFieldSettingsRequest request, CancellationToken cancellationToken)
    {
        var scope = EnumReader.Read<ConfigurationScope>(request.Scope, "Scope");
        await fieldAuthority.EnsureAsync(actorUserId, scope, request.ScopeId, cancellationToken);
        var saved = await fieldWriter.ReplaceAsync(scope, scope == ConfigurationScope.Platform ? null : request.ScopeId, request.Fields, cancellationToken);
        return await committer.CommitAsync(saved.MapToResponses(), cancellationToken);
    }
}
