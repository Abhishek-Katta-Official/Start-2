using Matrimony.Integrations.Notifications.Helpers;

namespace Matrimony.Integrations.Tests.Notifications;

public sealed class RecipientMaskTests
{
    [Theory]
    [InlineData("9876543210", "******3210")]
    [InlineData("+91 98765 43210", "********3210")]
    [InlineData("ravi.kumar@example.com", "r***@e***.com")]
    [InlineData("a@mail.example.co.in", "a***@m***.in")]
    [InlineData("", "***")]
    [InlineData("not a recipient", "***")]
    public void Masks_phones_and_emails(string recipient, string expected) =>
        Assert.Equal(expected, RecipientMask.Mask(recipient));

    [Fact]
    public void Leaves_user_ids_unchanged()
    {
        var userId = Guid.NewGuid().ToString();

        Assert.Equal(userId, RecipientMask.Mask(userId));
    }
}
