using System.Text.Json.Serialization;

namespace LBank.Net.Objects.Internal
{
    internal class LBankV3SocketResponseData
    {
        [JsonPropertyName("op")]
        public string Operation { get; set; } = string.Empty;
        [JsonPropertyName("code")]
        public int Code { get; set; }
        [JsonPropertyName("message")]
        public string? Message { get; set; }
    }
}
