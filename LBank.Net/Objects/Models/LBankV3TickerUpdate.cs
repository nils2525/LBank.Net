using System;
using System.Text.Json.Serialization;

namespace LBank.Net.Objects.Models;

/// <summary>
/// V3 API ticker stream update
/// </summary>
public record LBankV3TickerUpdate
{
    /// <summary>
    /// ["<c>s</c>"] Symbol
    /// </summary>
    [JsonPropertyName("s")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>t</c>"] Data timestamp
    /// </summary>
    [JsonPropertyName("t")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>p</c>"] Last trade price
    /// </summary>
    [JsonPropertyName("p")]
    public decimal? LastPrice { get; set; }
    /// <summary>
    /// ["<c>c</c>"] Price change in the last 24 hours as a fraction, for example `-0.039` for -3.9%
    /// </summary>
    [JsonPropertyName("c")]
    public decimal? PriceChangePercentage { get; set; }
    /// <summary>
    /// ["<c>o</c>"] Price 24 hours ago
    /// </summary>
    [JsonPropertyName("o")]
    public decimal? OpenPrice { get; set; }
    /// <summary>
    /// ["<c>h</c>"] Highest price in the last 24 hours
    /// </summary>
    [JsonPropertyName("h")]
    public decimal? HighPrice { get; set; }
    /// <summary>
    /// ["<c>l</c>"] Lowest price in the last 24 hours
    /// </summary>
    [JsonPropertyName("l")]
    public decimal? LowPrice { get; set; }
    /// <summary>
    /// ["<c>v</c>"] Volume in the last 24 hours in base asset
    /// </summary>
    [JsonPropertyName("v")]
    public decimal? Volume { get; set; }
    /// <summary>
    /// ["<c>tv</c>"] Turnover in the last 24 hours in quote asset
    /// </summary>
    [JsonPropertyName("tv")]
    public decimal? QuoteVolume { get; set; }
    /// <summary>
    /// ["<c>bp1</c>"] Best bid price, futures only
    /// </summary>
    [JsonPropertyName("bp1")]
    public decimal? BestBidPrice { get; set; }
    /// <summary>
    /// ["<c>bz1</c>"] Best bid quantity, futures only
    /// </summary>
    [JsonPropertyName("bz1")]
    public decimal? BestBidQuantity { get; set; }
    /// <summary>
    /// ["<c>ap1</c>"] Best ask price, futures only
    /// </summary>
    [JsonPropertyName("ap1")]
    public decimal? BestAskPrice { get; set; }
    /// <summary>
    /// ["<c>az1</c>"] Best ask quantity, futures only
    /// </summary>
    [JsonPropertyName("az1")]
    public decimal? BestAskQuantity { get; set; }
    /// <summary>
    /// ["<c>i</c>"] Index price, futures only
    /// </summary>
    [JsonPropertyName("i")]
    public decimal? IndexPrice { get; set; }
    /// <summary>
    /// ["<c>m</c>"] Mark price, futures only
    /// </summary>
    [JsonPropertyName("m")]
    public decimal? MarkPrice { get; set; }
    /// <summary>
    /// ["<c>f</c>"] Current funding rate, futures only
    /// </summary>
    [JsonPropertyName("f")]
    public decimal? FundingRate { get; set; }
    /// <summary>
    /// ["<c>pf</c>"] Predicted funding rate, futures only
    /// </summary>
    [JsonPropertyName("pf")]
    public decimal? PredictedFundingRate { get; set; }
    /// <summary>
    /// ["<c>fi</c>"] Funding interval in hours, futures only
    /// </summary>
    [JsonPropertyName("fi")]
    public int? FundingIntervalHours { get; set; }
    /// <summary>
    /// ["<c>nf</c>"] Next funding time, futures only
    /// </summary>
    [JsonPropertyName("nf")]
    public DateTime? NextFundingTime { get; set; }
    /// <summary>
    /// ["<c>oi</c>"] Open interest in base asset, futures only
    /// </summary>
    [JsonPropertyName("oi")]
    public decimal? OpenInterest { get; set; }
}
