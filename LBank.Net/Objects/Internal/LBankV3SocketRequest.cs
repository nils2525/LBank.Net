using System.Text.Json.Serialization;

namespace LBank.Net.Objects.Internal
{
    internal class LBankV3SocketRequest
    {
        [JsonPropertyName("op")]
        public string Operation { get; set; } = string.Empty;
        [JsonPropertyName("ts")]
        public long Timestamp { get; set; }
        [JsonPropertyName("tid")]
        public string Id { get; set; } = string.Empty;
        [JsonPropertyName("tps")]
        public LBankV3SocketTopic[] Topics { get; set; } = [];
    }
}
