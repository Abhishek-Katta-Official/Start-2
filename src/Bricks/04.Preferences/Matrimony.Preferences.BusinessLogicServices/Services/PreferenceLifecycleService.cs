using Matrimony.Preferences.BusinessLogicServices.Helpers;
using Matrimony.Preferences.BusinessLogicServices.Interfaces;
using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Services;

public sealed class PreferenceLifecycleService(
    PreferenceLoader loader,
    PreferenceAccessGuard access,
    PreferenceActivator activator,
    PreferenceTransitions transitions,
    PreferenceCommitter committer,
    PreferenceResponseBuilder responses) : IPreferenceLifecycleService
{
    public Task<PreferenceSetResponse> ActivateAsync(PreferenceCommand command, ActivatePreferencesRequest request, CancellationToken cancellationToken) =>
        RunAsync(command, PreferencePermissions.Activate, preference => activator.ActivateAsync(preference, command, request, cancellationToken), cancellationToken);

    public Task<PreferenceSetResponse> PauseAsync(PreferenceCommand command, PreferenceReasonRequest request, CancellationToken cancellationToken) =>
        MoveAsync(command, PreferencePermissions.Pause, PreferenceLifecycleAction.Pause, request.Reason, cancellationToken);

    public Task<PreferenceSetResponse> ArchiveAsync(PreferenceCommand command, PreferenceReasonRequest request, CancellationToken cancellationToken) =>
        MoveAsync(command, PreferencePermissions.Archive, PreferenceLifecycleAction.Archive, request.Reason, cancellationToken);

    public Task<PreferenceSetResponse> RestoreAsync(PreferenceCommand command, PreferenceReasonRequest request, CancellationToken cancellationToken) =>
        MoveAsync(command, PreferencePermissions.Archive, PreferenceLifecycleAction.Restore, request.Reason, cancellationToken);

    public Task<PreferenceSetResponse> ConfirmAsync(PreferenceCommand command, CancellationToken cancellationToken) =>
        MoveAsync(command, PreferencePermissions.Update, PreferenceLifecycleAction.Confirm, null, cancellationToken);

    private Task<PreferenceSetResponse> MoveAsync(PreferenceCommand command, string permission, PreferenceLifecycleAction action, string? reason, CancellationToken cancellationToken) =>
        RunAsync(command, permission, preference =>
        {
            transitions.Move(preference, action, command.Actor, reason);
            return Task.CompletedTask;
        }, cancellationToken);

    private async Task<PreferenceSetResponse> RunAsync(PreferenceCommand command, string permission, Func<PartnerPreference, Task> act, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(command, permission, cancellationToken);
        var preference = await loader.RequireAsync(command, cancellationToken);
        await act(preference);
        await committer.CommitAsync(cancellationToken);
        return await responses.BuildAsync(preference, command, cancellationToken);
    }
}
