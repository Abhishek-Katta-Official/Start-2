using Matrimony.PrivacySafety.BusinessLogicServices.Helpers;
using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.Domain.Values;
using Matrimony.PrivacySafety.Tests.Fakes;
using Matrimony.SharedKernel.Members;
using static Matrimony.PrivacySafety.Tests.PrivacySafetyTestData;

namespace Matrimony.PrivacySafety.Tests;

public sealed class RegistrationConsentImportTests
{
    private const string RegistrationPayload = """{"memberNumber":"MBR-000009","memberType":"Individual","consentVersion":"2026-12","consentChannel":"Mobile","consentCapturedByUserId":"019b0000-0000-7000-8000-000000000b0b","consent.Terms":"Granted","consent.Privacy":"Granted","consent.Marketing":"Denied","consent.DataProcessing":"Granted"}""";

    [Fact]
    public void Member_consent_types_map_to_purposes_and_unknown_types_are_dropped()
    {
        var decisions = RegistrationConsentRules.DecisionsFor([("Terms", true), ("Privacy", true), ("Marketing", true), ("Marketing", false), ("ServiceCommunication", true)]);

        Assert.Equal([new("TERMS", true), new("PRIVACY_NOTICE", true), new RegistrationConsentDecision("MARKETING_EMAIL", false)], decisions);
    }

    [Fact]
    public void The_registration_payload_becomes_an_import_with_its_channel_and_actor()
    {
        var import = RegistrationConsentPayloadReader.Read(Created(RegistrationPayload));

        Assert.NotNull(import);
        Assert.Equal((Alice, Bob, ConsentCaptureChannel.Mobile, Now, RegistrationConsentRules.RegistrationEvidence), (import.SubjectUserId, import.CapturedByUserId, import.Channel, import.CapturedOn, import.EvidenceReference));
        Assert.Equal(["TERMS", "PRIVACY_NOTICE", "MARKETING_EMAIL"], import.Decisions.Select(decision => decision.PurposeCode));
    }

    [Fact]
    public void A_member_created_event_without_consents_imports_nothing()
    {
        Assert.Null(RegistrationConsentPayloadReader.Read(Created("""{"memberNumber":"MBR-000001","memberType":"Individual"}""")));
        Assert.Null(RegistrationConsentPayloadReader.Read(Created(string.Empty)));
    }

    [Fact]
    public void A_payload_without_channel_or_actor_falls_back_to_web_and_the_member()
    {
        var import = RegistrationConsentPayloadReader.Read(Created("""{"consent.Terms":"Granted"}"""))!;

        Assert.Equal((Alice, ConsentCaptureChannel.Web), (import.CapturedByUserId, import.Channel));
    }

    [Fact]
    public void A_purpose_already_decided_in_the_privacy_centre_is_not_imported_again()
    {
        var purpose = Catalogue()[0];

        Assert.True(RegistrationConsentRules.CanImport(purpose, new("TERMS", true), ConsentCaptureChannel.Web, [], Now));
        Assert.False(RegistrationConsentRules.CanImport(purpose, new("TERMS", true), ConsentCaptureChannel.Web, [Recorded("TERMS")], Now));
    }

    [Fact]
    public void Imports_that_break_a_consent_rule_are_skipped_instead_of_failing()
    {
        var (terms, marketing) = (Catalogue()[0], Catalogue()[2]);

        Assert.False(RegistrationConsentRules.CanImport(terms, new("TERMS", false), ConsentCaptureChannel.Web, [], Now));
        Assert.False(RegistrationConsentRules.CanImport(marketing, new("MARKETING_EMAIL", true), ConsentCaptureChannel.Admin, [], Now));
        Assert.False(RegistrationConsentRules.CanImport(null, new("UNKNOWN", true), ConsentCaptureChannel.Web, [], Now));
    }

    [Fact]
    public async Task Importing_the_same_registration_twice_records_each_purpose_once()
    {
        var (records, audit, outbox) = (new FakeConsentRecordRepository(), new FakePrivacyAuditRepository(), new FakePrivacySafetyOutboxRepository());
        var importer = new RegistrationConsentImporter(new FakeConsentCatalogueRepository(Catalogue()), records, new PrivacySafetyRecorder(audit, outbox, new FixedTimeProvider(Now)));
        var import = RegistrationConsentPayloadReader.Read(Created(RegistrationPayload))!;

        Assert.Equal((3, 0), (await importer.ImportAsync(import, CancellationToken.None), await importer.ImportAsync(import, CancellationToken.None)));
        Assert.Equal([ConsentStatus.Granted, ConsentStatus.Granted, ConsentStatus.Denied], records.Records.Select(record => record.Status));
        Assert.Equal((3, 3, Bob), (audit.Entries.Count, outbox.Messages.Count, records.Records[0].CapturedByUserId));
    }

    [Fact]
    public void A_backfill_imports_only_the_granted_registration_consents()
    {
        var import = new List<string> { "Terms", "Privacy", "DataProcessing" }.MapToBackfillImport(Alice, Now);

        Assert.Equal((Alice, RegistrationConsentRules.BackfillEvidence), (import.CapturedByUserId, import.EvidenceReference));
        Assert.Equal([new("TERMS", true), new RegistrationConsentDecision("PRIVACY_NOTICE", true)], import.Decisions);
    }

    private static MemberEventEnvelope Created(string payload) =>
        new(Guid.NewGuid(), MemberEventTypes.MemberCreated, Guid.NewGuid(), Alice, null, payload, Now);

    private static ConsentRecord Recorded(string purposeCode) =>
        ConsentRecord.Capture(new ConsentCapture(Alice, purposeCode, true, ConsentCaptureChannel.Web, 1, Alice, null, null), Now);

    private static IReadOnlyList<ConsentPurpose> Catalogue() =>
    [
        Define("TERMS", ConsentCategory.Essential, true, [ConsentCaptureChannel.Web, ConsentCaptureChannel.Mobile, ConsentCaptureChannel.Branch, ConsentCaptureChannel.Admin]),
        Define("PRIVACY_NOTICE", ConsentCategory.Essential, true, [ConsentCaptureChannel.Web, ConsentCaptureChannel.Mobile, ConsentCaptureChannel.Branch, ConsentCaptureChannel.Admin]),
        Define("MARKETING_EMAIL", ConsentCategory.Marketing, false, [ConsentCaptureChannel.Web, ConsentCaptureChannel.Mobile, ConsentCaptureChannel.Branch]),
    ];

    private static ConsentPurpose Define(string code, ConsentCategory category, bool isRequired, IReadOnlyList<ConsentCaptureChannel> channels) =>
        ConsentPurpose.Define(new ConsentPurposeDefinition(code, code, code, category, isRequired, channels, null, 1), Now.AddDays(-1));
}
