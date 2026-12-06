using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.DTOs.Requests;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class ConsentTextPublisher(IConsentCatalogueRepository catalogue, PrivacySafetyRecorder recorder, TimeProvider timeProvider)
{
    public async Task<ConsentPurpose> PublishAsync(Guid actorUserId, string purposeCode, PublishConsentTextRequest request, CancellationToken cancellationToken)
    {
        ConsentRules.EnsureWording(request.Wording);
        var purpose = await catalogue.FindPurposeAsync(purposeCode.Trim().ToUpperInvariant(), cancellationToken) ?? throw PrivacySafetyErrors.NotFound();
        catalogue.AddText(ConsentText.Publish(purpose.Code, purpose.PublishNextTextVersion(), request.Wording.Trim(), actorUserId, timeProvider.GetUtcNow()));
        recorder.Audit(actorUserId, null, "consent.text.publish", nameof(ConsentPurpose), purpose.Id, $"{purpose.Code} version {purpose.CurrentTextVersion}");
        return purpose;
    }
}
