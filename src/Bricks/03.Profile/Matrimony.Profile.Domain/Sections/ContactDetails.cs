using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.Domain.Sections;

public sealed record ContactDetails(string? ContactEmail, string? AlternatePhone, string? IncomeVisibility)
{
    public static ContactDetails Empty => new(null, null, null);

    public ContactDetails Normalized() =>
        this with { ContactEmail = ContactEmail.TrimToNull(), AlternatePhone = AlternatePhone.TrimToNull(), IncomeVisibility = IncomeVisibility.TrimToNull() };
}
