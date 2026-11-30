using System.Text.Json.Serialization;

namespace LBank.Net.Objects.Internal
{
    internal class LBankV3SocketTopicParameters
    {
        [JsonPropertyName("pairs")]
        public string[] Symbols { get; set; } = [];
        [JsonPropertyName("l"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? Depth { get; set; }
    }
}
