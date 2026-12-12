using Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

namespace Matrimony.PrivacySafety.Tests.Fakes;

public sealed class PrivacyPreferenceChangerFixture
{
    public PrivacyPreferenceChangerFixture()
    {
        var time = new FixedTimeProvider(PrivacySafetyTestData.Now);
        Changer = new PrivacyPreferenceChanger(Preferences, new PrivacySafetyRecorder(Audit, Outbox, time), time);
    }

    public FakePrivacyPreferenceRepository Preferences { get; } = new();

    public FakePrivacyAuditRepository Audit { get; } = new();

    public FakePrivacySafetyOutboxRepository Outbox { get; } = new();

    public PrivacyPreferenceChanger Changer { get; }
}
