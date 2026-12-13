using System.Text.Json;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.Domain.Values;
using Matrimony.SharedKernel.Members;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public static class RegistrationConsentPayloadReader
{
    public const string ConsentPrefix = "consent.";

    public const string ChannelKey = "consentChannel";

    public const string CapturedByKey = "consentCapturedByUserId";

    public const string GrantedValue = "Granted";

    public static RegistrationConsentImport? Read(MemberEventEnvelope memberEvent)
    {
        var data = Parse(memberEvent.Payload);
        var decisions = RegistrationConsentRules.DecisionsFor(data.Where(pair => pair.Key.StartsWith(ConsentPrefix, StringComparison.Ordinal)).Select(pair => (pair.Key[ConsentPrefix.Length..], pair.Value == GrantedValue)));
        return decisions.Count == 0
            ? null
            : new RegistrationConsentImport(memberEvent.MemberUserId, ReadCapturedBy(data, memberEvent.MemberUserId), ReadChannel(data), decisions, memberEvent.OccurredOn, RegistrationConsentRules.RegistrationEvidence);
    }

    private static Dictionary<string, string?> Parse(string payload) =>
        string.IsNullOrWhiteSpace(payload) ? [] : JsonSerializer.Deserialize<Dictionary<string, string?>>(payload) ?? [];

    private static Guid ReadCapturedBy(Dictionary<string, string?> data, Guid memberUserId) =>
        Guid.TryParse(data.GetValueOrDefault(CapturedByKey), out var capturedBy) && capturedBy != Guid.Empty ? capturedBy : memberUserId;

    private static ConsentCaptureChannel ReadChannel(Dictionary<string, string?> data) =>
        Enum.TryParse<ConsentCaptureChannel>(data.GetValueOrDefault(ChannelKey), out var channel) ? channel : ConsentCaptureChannel.Web;
}
