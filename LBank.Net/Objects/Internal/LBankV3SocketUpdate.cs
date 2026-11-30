using System;
using System.Text.Json.Serialization;

namespace LBank.Net.Objects.Internal
{
    internal class LBankV3SocketUpdate
    {
        [JsonPropertyName("ts")]
        public DateTime Timestamp { get; set; }
        [JsonPropertyName("tps")]
        public LBankV3SocketTopic Topic { get; set; } = new LBankV3SocketTopic();
    }
}
