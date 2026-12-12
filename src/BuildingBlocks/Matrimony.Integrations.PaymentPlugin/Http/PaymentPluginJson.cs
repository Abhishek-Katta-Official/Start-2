using System.Text.Json;
using System.Text.Json.Serialization;

namespace Matrimony.Integrations.PaymentPlugin.Http;

public static class PaymentPluginJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };
}
