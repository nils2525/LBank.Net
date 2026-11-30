using System.Text.Json.Serialization;

namespace LBank.Net.Objects.Internal
{
    internal record LBankV3Response
    {
        [JsonPropertyName("code")]
        public int Code { get; set; }
        [JsonPropertyName("message")]
        public string? Message { get; set; }
    }
}
