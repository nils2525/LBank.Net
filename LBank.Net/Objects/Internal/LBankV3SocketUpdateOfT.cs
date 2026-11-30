using System.Text.Json.Serialization;

namespace LBank.Net.Objects.Internal
{
    internal class LBankV3SocketUpdate<T> : LBankV3SocketUpdate
    {
        [JsonPropertyName("data")]
        public T Data { get; set; } = default!;
    }
}
