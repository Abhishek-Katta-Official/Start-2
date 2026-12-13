using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.Domain.Values;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class RegistrationConsentImporter(IConsentCatalogueRepository catalogue, IConsentRecordRepository records, PrivacySafetyRecorder recorder)
{
    public const string AuditAction = "consent.import";

    public async Task<int> ImportAsync(RegistrationConsentImport import, CancellationToken cancellationToken)
    {
        var purposes = (await catalogue.ListPurposesAsync(cancellationToken)).ToDictionary(purpose => purpose.Code);
        var existing = await records.ListBySubjectAsync(import.SubjectUserId, cancellationToken);
        var accepted = import.Decisions.Where(decision => RegistrationConsentRules.CanImport(purposes.GetValueOrDefault(decision.PurposeCode), decision, import.Channel, existing, import.CapturedOn)).ToList();
        accepted.ForEach(decision => Add(ConsentRecord.Capture(import.MapToCapture(decision, purposes[decision.PurposeCode]), import.CapturedOn), import.CapturedByUserId));
        return accepted.Count;
    }

    private void Add(ConsentRecord record, Guid actorUserId)
    {
        records.Add(record);
        recorder.Raise(record.Status == ConsentStatus.Granted ? PrivacySafetyEventTypes.ConsentGranted : PrivacySafetyEventTypes.ConsentWithdrawn, record.SubjectUserId, null, record.PurposeCode);
        recorder.Audit(actorUserId, record.SubjectUserId, AuditAction, nameof(ConsentRecord), record.Id, $"{record.PurposeCode}: {record.Status}");
    }
}
