using System.Text.Json.Serialization;

namespace LBank.Net.Objects.Internal
{
    internal record LBankV3List<T>
    {
        [JsonPropertyName("list")]
        public T[] List { get; set; } = [];
    }
}
