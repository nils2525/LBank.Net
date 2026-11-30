using System.Text.Json.Serialization;

namespace LBank.Net.Objects.Internal
{
    internal record LBankV3Response<T> : LBankV3Response
    {
        [JsonPropertyName("data")]
        public T? Data { get; set; }
    }
}
