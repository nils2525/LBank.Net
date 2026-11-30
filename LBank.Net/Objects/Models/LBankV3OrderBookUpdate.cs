using System;
using System.Text.Json.Serialization;

namespace LBank.Net.Objects.Models;

/// <summary>
/// V3 API order book stream update. Every update is a snapshot of the best levels up to <see cref="Depth"/>.
/// </summary>
public record LBankV3OrderBookUpdate
{
    /// <summary>
    /// ["<c>s</c>"] Symbol
    /// </summary>
    [JsonPropertyName("s")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>l</c>"] Number of levels per side
    /// </summary>
    [JsonPropertyName("l")]
    public int Depth { get; set; }
    /// <summary>
    /// ["<c>b</c>"] Bids, best price first
    /// </summary>
    [JsonPropertyName("b")]
    public LBankOrderBookEntry[] Bids { get; set; } = [];
    /// <summary>
    /// ["<c>a</c>"] Asks, best price first
    /// </summary>
    [JsonPropertyName("a")]
    public LBankOrderBookEntry[] Asks { get; set; } = [];
    /// <summary>
    /// ["<c>t</c>"] Snapshot timestamp
    /// </summary>
    [JsonPropertyName("t")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>q</c>"] Sequence number. The value may repeat or skip, so it cannot detect missed updates.
    /// </summary>
    [JsonPropertyName("q")]
    public long Sequence { get; set; }
}
