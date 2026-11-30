using System;
using System.Text.Json.Serialization;

namespace LBank.Net.Objects.Models;

/// <summary>
/// V3 API order book snapshot
/// </summary>
public record LBankV3OrderBook
{
    /// <summary>
    /// ["<c>symbol</c>"] Symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>snapshotTime</c>"] Snapshot timestamp
    /// </summary>
    [JsonPropertyName("snapshotTime")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>bids</c>"] Bids, best price first
    /// </summary>
    [JsonPropertyName("bids")]
    public LBankV3OrderBookEntry[] Bids { get; set; } = [];
    /// <summary>
    /// ["<c>asks</c>"] Asks, best price first
    /// </summary>
    [JsonPropertyName("asks")]
    public LBankV3OrderBookEntry[] Asks { get; set; } = [];
    /// <summary>
    /// ["<c>lastPrice</c>"] Last trade price
    /// </summary>
    [JsonPropertyName("lastPrice")]
    public decimal? LastPrice { get; set; }
}
