using LBank.Net.Enums;
using System.Text.Json.Serialization;

namespace LBank.Net.Objects.Internal
{
    internal class LBankV3SocketTopic
    {
        [JsonPropertyName("t")]
        public string Topic { get; set; } = string.Empty;
        [JsonPropertyName("ch")]
        public Category Category { get; set; }
        [JsonPropertyName("p")]
        public LBankV3SocketTopicParameters Parameters { get; set; } = new LBankV3SocketTopicParameters();
    }
}
