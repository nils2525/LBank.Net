using System;
using System.Text.Json.Serialization;

namespace LBank.Net.Objects.Models;

/// <summary>
/// V3 API trade stream update. The first update after (re)subscribing contains up to 50 recent trades.
/// </summary>
public record LBankV3TradeUpdate
{
    /// <summary>
    /// ["<c>s</c>"] Symbol
    /// </summary>
    [JsonPropertyName("s")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>t</c>"] Push timestamp
    /// </summary>
    [JsonPropertyName("t")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>x</c>"] Trades
    /// </summary>
    [JsonPropertyName("x")]
    public LBankV3StreamTrade[] Trades { get; set; } = [];
}
