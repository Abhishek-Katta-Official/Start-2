using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Events;
using Matrimony.Member.Domain.Values;
using static Matrimony.Member.Tests.MemberTestData;

namespace Matrimony.Member.Tests;

public sealed class MemberCreatedPayloadTests
{
    [Fact]
    public void RegistrationConsentsTravelWithTheMemberCreatedEvent()
    {
        var consents = new RegistrationConsents([new(ConsentType.Terms, true), new(ConsentType.Privacy, true), new(ConsentType.Marketing, false)], "2026-12", ConsentChannel.Mobile);

        var data = Created(consents).Data;

        Assert.Equal(("Granted", "Granted", "Denied"), (data["consent.Terms"], data["consent.Privacy"], data["consent.Marketing"]));
        Assert.Equal(("2026-12", "Mobile", MemberKeyUser.ToString(), "MBR-000009"), (data["consentVersion"], data["consentChannel"], data["consentCapturedByUserId"], data["memberNumber"]));
    }

    [Fact]
    public void TheLastDecisionForARepeatedConsentTypeWins()
    {
        var consents = new RegistrationConsents([new(ConsentType.Marketing, true), new(ConsentType.Marketing, false)], "2026-12", ConsentChannel.Web);

        Assert.Equal("Denied", Created(consents).Data["consent.Marketing"]);
    }

    [Fact]
    public void AMemberRegisteredWithoutConsentsCarriesNoConsentKeys() =>
        Assert.DoesNotContain(Created(RegistrationConsents.None).Data.Keys, key => key.StartsWith("consent", StringComparison.Ordinal));

    private static MemberDomainEvent Created(RegistrationConsents consents) =>
        MemberAccount.Register(MemberKeyUser, MemberType.Individual, ProfileFor.Myself, "MBR-000009", MemberAccountStatus.Active, consents, Context(MemberKeyUser))
            .DomainEvents.OfType<MemberDomainEvent>().Single(domainEvent => domainEvent.EventType == "MemberCreated");
}
