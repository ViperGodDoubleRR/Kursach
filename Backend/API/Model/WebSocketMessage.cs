using System.Text.Json;
using System.Text.Json.Serialization;

namespace API.Model
{
    public class WebSocketMessage
    {
        [JsonPropertyName("entity")]
        public string Entity { get; set; } = string.Empty;

        [JsonPropertyName("action")]
        public string Action { get; set; } = string.Empty;

        [JsonPropertyName("data")]
        public JsonElement Data { get; set; }
    }
}