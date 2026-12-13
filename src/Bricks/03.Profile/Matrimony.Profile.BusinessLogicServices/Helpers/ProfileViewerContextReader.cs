using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileViewerContextReader(IPrivacyPolicyDecider privacy, StaffScopeGuard staff)
{
    public async Task<ProfileViewerContext> ReadAsync(Guid viewerUserId, CancellationToken cancellationToken)
    {
        var hasStaffViewPermission = await staff.HasPermissionAsync(viewerUserId, ProfilePermissions.View, cancellationToken);
        try
        {
            var withheld = await privacy.ListWithheldSubjectsAsync(viewerUserId, PrivacyActions.ViewProfile, cancellationToken);
            return new ProfileViewerContext(viewerUserId, withheld.IsActorRestricted, withheld.UserIds.ToHashSet(), hasStaffViewPermission);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return ProfileViewerContext.FailClosed(viewerUserId, hasStaffViewPermission);
        }
    }
}
