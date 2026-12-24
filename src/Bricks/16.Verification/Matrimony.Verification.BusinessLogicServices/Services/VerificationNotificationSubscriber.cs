using Matrimony.Integrations.Abstractions.Notifications;
using Matrimony.SharedKernel.Notifications;
using Matrimony.SharedKernel.Verification;
using Matrimony.Verification.Domain.Rules;

namespace Matrimony.Verification.BusinessLogicServices.Services;

public sealed class VerificationNotificationSubscriber(INotificationRequestPublisher publisher) : IVerificationEventSubscriber
{
    private const string VerificationLink = "/verification";

    private static readonly IReadOnlyDictionary<string, string> TypeCodes = new Dictionary<string, string>
    {
        [VerificationEventTypes.Approved] = NotificationTemplateCodes.VerificationApproved,
        [VerificationEventTypes.NotApproved] = NotificationTemplateCodes.VerificationNotApproved,
        [VerificationEventTypes.AppealUpheld] = NotificationTemplateCodes.VerificationNotApproved,
        [VerificationEventTypes.MoreInformationRequested] = NotificationTemplateCodes.VerificationMoreInformation,
        [VerificationEventTypes.ExpiringSoon] = NotificationTemplateCodes.VerificationExpiring,
        [VerificationEventTypes.Expired] = NotificationTemplateCodes.VerificationEnded,
        [VerificationEventTypes.ClaimChanged] = NotificationTemplateCodes.VerificationEnded,
    };

    public Task HandleAsync(VerificationEventEnvelope verificationEvent, CancellationToken cancellationToken) =>
        TypeCodes.TryGetValue(verificationEvent.EventType, out var typeCode)
            ? publisher.PublishAsync(Describe(verificationEvent, typeCode), cancellationToken)
            : Task.CompletedTask;

    private static NotificationRequest Describe(VerificationEventEnvelope verificationEvent, string typeCode) =>
        new(NotificationSourceModules.Verification, verificationEvent.EventId, verificationEvent.MemberUserId, typeCode, ReadVariables(verificationEvent), VerificationLink, null, null, null, verificationEvent.OccurredOn);

    private static Dictionary<string, string> ReadVariables(VerificationEventEnvelope verificationEvent) => new()
    {
        ["caseId"] = verificationEvent.CaseId.ToString(),
        ["checkName"] = VerificationTypeCatalogue.Require(verificationEvent.TypeCode).Title,
    };
}
