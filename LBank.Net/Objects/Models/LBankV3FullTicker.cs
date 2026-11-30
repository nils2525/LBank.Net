using System;
using System.Text.Json.Serialization;

namespace LBank.Net.Objects.Models;

/// <summary>
/// V3 API ticker entry of the all-symbols ticker request
/// </summary>
public record LBankV3FullTicker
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
    /// ["<c>c</c>"] Last trade price
    /// </summary>
    [JsonPropertyName("c")]
    public decimal? LastPrice { get; set; }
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
    /// ["<c>u</c>"] Turnover in the last 24 hours in quote asset
    /// </summary>
    [JsonPropertyName("u")]
    public decimal? QuoteVolume { get; set; }
    /// <summary>
    /// ["<c>p</c>"] Price change in the last 24 hours as a fraction, for example `-0.039` for -3.9%
    /// </summary>
    [JsonPropertyName("p")]
    public decimal? PriceChangePercentage { get; set; }
    /// <summary>
    /// ["<c>b</c>"] Best bid price; empty for spot
    /// </summary>
    [JsonPropertyName("b")]
    public decimal? BestBidPrice { get; set; }
    /// <summary>
    /// ["<c>bs</c>"] Best bid quantity; empty for spot
    /// </summary>
    [JsonPropertyName("bs")]
    public decimal? BestBidQuantity { get; set; }
    /// <summary>
    /// ["<c>a</c>"] Best ask price; empty for spot
    /// </summary>
    [JsonPropertyName("a")]
    public decimal? BestAskPrice { get; set; }
    /// <summary>
    /// ["<c>as</c>"] Best ask quantity; empty for spot
    /// </summary>
    [JsonPropertyName("as")]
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
    /// ["<c>fi</c>"] Funding interval in hours, futures only; `0` for spot
    /// </summary>
    [JsonPropertyName("fi")]
    public int? FundingIntervalHours { get; set; }
    /// <summary>
    /// ["<c>n</c>"] Next funding time, futures only
    /// </summary>
    [JsonPropertyName("n")]
    public DateTime? NextFundingTime { get; set; }
    /// <summary>
    /// ["<c>oi</c>"] Open interest in base asset, futures only
    /// </summary>
    [JsonPropertyName("oi")]
    public decimal? OpenInterest { get; set; }
}
