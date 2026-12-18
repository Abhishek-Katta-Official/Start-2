using System.Text.Json;

namespace Matrimony.Notification.BusinessLogicServices.Helpers;

public static class NotificationJson
{
    public static JsonSerializerOptions Options { get; } = new(JsonSerializerDefaults.Web);
}
