using System;
using System.Text.Json.Serialization;

namespace LBank.Net.Objects.Internal
{
    internal record LBankV3ServerTime
    {
        [JsonPropertyName("serverTime")]
        public DateTime ServerTime { get; set; }
    }
}
