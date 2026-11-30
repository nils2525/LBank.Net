using System.Text.Json.Serialization;

namespace LBank.Net.Objects.Internal
{
    internal class LBankV3Heartbeat
    {
        [JsonPropertyName("op")]
        public string Operation { get; set; } = string.Empty;
        [JsonPropertyName("ts")]
        public long Timestamp { get; set; }
    }
}
