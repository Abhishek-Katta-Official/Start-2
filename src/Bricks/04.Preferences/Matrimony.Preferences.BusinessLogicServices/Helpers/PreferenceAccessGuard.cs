using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel.Members;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceAccessGuard(IMemberAccessReader memberAccess, PreferenceStaffScope staff)
{
    public async Task EnsureAsync(PreferenceCommand command, string staffPermission, CancellationToken cancellationToken)
    {
        if (!await CanAsync(command, staffPermission, cancellationToken)) throw PreferenceErrors.Forbidden();
    }

    public async Task<bool> CanAsync(PreferenceCommand command, string staffPermission, CancellationToken cancellationToken) =>
        command.Actor.Source switch
        {
            PreferenceChangeSource.Member => command.Actor.UserId == command.MemberUserId,
            PreferenceChangeSource.Delegate => await memberAccess.CanActForAsync(command.Actor.UserId, command.MemberUserId, MemberAccessArea.Profile, cancellationToken),
            PreferenceChangeSource.Staff => await staff.HasScopedPermissionAsync(command.Actor.UserId, command.MemberUserId, staffPermission, cancellationToken),
            _ => true,
        };

    public async Task<bool> SeesSensitiveAsync(PreferenceActor actor, CancellationToken cancellationToken) =>
        !actor.IsStaff || await staff.HasPermissionAsync(actor.UserId, PreferencePermissions.SensitiveView, cancellationToken);
}
