using System.Text.Json.Serialization;

namespace LBank.Net.Objects.Internal
{
    internal class LBankV3SocketResponse
    {
        [JsonPropertyName("data")]
        public LBankV3SocketResponseData Data { get; set; } = new LBankV3SocketResponseData();
        [JsonPropertyName("tid")]
        public string? Id { get; set; }
        [JsonPropertyName("tps")]
        public LBankV3SocketTopic? Topic { get; set; }
    }
}
