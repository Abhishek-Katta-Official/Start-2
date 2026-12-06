using Matrimony.SharedKernel;
using Matrimony.Tenant.Domain.Enums;
using Matrimony.Tenant.Domain.Rules;

namespace Matrimony.Tenant.Tests;

public sealed class TenantDetailsTests
{
    [Theory]
    [InlineData("ab")]
    [InlineData("-ABC")]
    [InlineData("ABCDEFGHIJKLMNOPQ")]
    [InlineData("AB C")]
    [InlineData(null)]
    public void Invalid_codes_are_rejected(string? code)
    {
        Assert.Equal("tenant.code_invalid", Assert.Throws<BusinessRuleException>(() => TenantCodeRules.Normalize(code)).Code);
    }

    [Fact]
    public void Codes_are_trimmed_and_upper_cased()
    {
        Assert.Equal("SLMB-2", TenantCodeRules.Normalize(" slmb-2 "));
    }

    [Fact]
    public void Missing_locale_and_names_are_listed()
    {
        var details = TenantTestData.Details() with { LegalName = "", CountryCode = "India", DefaultTimeZone = "IST", DefaultCulture = "english" };

        var error = Assert.Throws<BusinessRuleException>(() => TenantDetailsRules.Validate(details));

        Assert.Equal("tenant.details_invalid", error.Code);
        Assert.Equal(4, error.Details.Count);
    }

    [Fact]
    public void Validation_normalizes_codes_and_email()
    {
        var details = TenantDetailsRules.Validate(TenantTestData.Details());

        Assert.Equal("INR", details.DefaultCurrency);
        Assert.Equal("owner@example.com", details.PrimaryContactEmail);
    }

    [Fact]
    public void Update_reports_only_changed_fields()
    {
        var tenant = TenantTestData.ProvisionedTenant();

        var changed = tenant.UpdateDetails(TenantTestData.Details() with { City = "Guntur", DisplayName = "Sri Rama" }, TenantTestData.Now);

        Assert.Equal(["DisplayName", "City"], changed);
        Assert.Equal("SRRB", tenant.Code);
    }

    [Fact]
    public void Version_mismatch_is_a_concurrent_change()
    {
        var error = Assert.Throws<BusinessRuleException>(() => TenantVersionRules.EnsureMatches([1, 2, 3], "AAAA"));

        Assert.Equal("tenant.concurrent_change", error.Code);
        TenantVersionRules.EnsureMatches([1, 2, 3], null);
        TenantVersionRules.EnsureMatches([1, 2, 3], Convert.ToBase64String([1, 2, 3]));
    }

    [Fact]
    public void Tenant_type_is_kept()
    {
        Assert.Equal(TenantType.Bureau, TenantTestData.ProvisionedTenant().TenantType);
    }
}
