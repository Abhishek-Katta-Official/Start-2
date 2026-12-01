using Matrimony.Profile.Domain.Sections;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public static class ProfileNameFormatter
{
    public static string FormatDisplayName(this BasicDetails basic) =>
        basic.LastName.IsBlank() ? FirstNameOf(basic) : $"{FirstNameOf(basic)} {basic.LastName![0]}.";

    public static string FormatInitials(this BasicDetails basic) =>
        $"{FirstNameOf(basic)[0]}{(basic.LastName.IsBlank() ? string.Empty : basic.LastName![0].ToString())}".ToUpperInvariant();

    private static string FirstNameOf(BasicDetails basic) => basic.FirstName.TrimToNull() ?? "Member";
}
