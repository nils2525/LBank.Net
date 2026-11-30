using System;
using System.Text.Json.Serialization;

namespace LBank.Net.Objects.Models;

/// <summary>
/// V3 API ticker info for a requested symbol
/// </summary>
public record LBankV3Ticker
{
    /// <summary>
    /// ["<c>symbol</c>"] Symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>ts</c>"] Data timestamp
    /// </summary>
    [JsonPropertyName("ts")]
    public DateTime Timestamp { get; set; }
    /// <summary>
    /// ["<c>lastPrice</c>"] Last trade price
    /// </summary>
    [JsonPropertyName("lastPrice")]
    public decimal? LastPrice { get; set; }
    /// <summary>
    /// ["<c>openPrice24</c>"] Price 24 hours ago
    /// </summary>
    [JsonPropertyName("openPrice24")]
    public decimal? OpenPrice { get; set; }
    /// <summary>
    /// ["<c>highestPrice24</c>"] Highest price in the last 24 hours
    /// </summary>
    [JsonPropertyName("highestPrice24")]
    public decimal? HighPrice { get; set; }
    /// <summary>
    /// ["<c>lowestPrice24</c>"] Lowest price in the last 24 hours
    /// </summary>
    [JsonPropertyName("lowestPrice24")]
    public decimal? LowPrice { get; set; }
    /// <summary>
    /// ["<c>volume24</c>"] Volume in the last 24 hours in base asset
    /// </summary>
    [JsonPropertyName("volume24")]
    public decimal? Volume { get; set; }
    /// <summary>
    /// ["<c>turnover24</c>"] Turnover in the last 24 hours in quote asset
    /// </summary>
    [JsonPropertyName("turnover24")]
    public decimal? QuoteVolume { get; set; }
    /// <summary>
    /// ["<c>price24hPcnt</c>"] Price change in the last 24 hours as a fraction, for example `-0.039` for -3.9%
    /// </summary>
    [JsonPropertyName("price24hPcnt")]
    public decimal? PriceChangePercentage { get; set; }
    /// <summary>
    /// ["<c>bid1Price</c>"] Best bid price
    /// </summary>
    [JsonPropertyName("bid1Price")]
    public decimal? BestBidPrice { get; set; }
    /// <summary>
    /// ["<c>bid1Size</c>"] Best bid quantity
    /// </summary>
    [JsonPropertyName("bid1Size")]
    public decimal? BestBidQuantity { get; set; }
    /// <summary>
    /// ["<c>ask1Price</c>"] Best ask price
    /// </summary>
    [JsonPropertyName("ask1Price")]
    public decimal? BestAskPrice { get; set; }
    /// <summary>
    /// ["<c>ask1Size</c>"] Best ask quantity
    /// </summary>
    [JsonPropertyName("ask1Size")]
    public decimal? BestAskQuantity { get; set; }
    /// <summary>
    /// ["<c>indexPrice</c>"] Index price, futures only
    /// </summary>
    [JsonPropertyName("indexPrice")]
    public decimal? IndexPrice { get; set; }
    /// <summary>
    /// ["<c>markPrice</c>"] Mark price, futures only
    /// </summary>
    [JsonPropertyName("markPrice")]
    public decimal? MarkPrice { get; set; }
    /// <summary>
    /// ["<c>fundingRate</c>"] Current funding rate, futures only
    /// </summary>
    [JsonPropertyName("fundingRate")]
    public decimal? FundingRate { get; set; }
    /// <summary>
    /// ["<c>fundingRateInterval</c>"] Funding interval in hours, futures only
    /// </summary>
    [JsonPropertyName("fundingRateInterval")]
    public int? FundingIntervalHours { get; set; }
    /// <summary>
    /// ["<c>nextFundingRateTime</c>"] Next funding time, futures only
    /// </summary>
    [JsonPropertyName("nextFundingRateTime")]
    public DateTime? NextFundingTime { get; set; }
    /// <summary>
    /// ["<c>openInterest</c>"] Open interest in base asset, futures only
    /// </summary>
    [JsonPropertyName("openInterest")]
    public decimal? OpenInterest { get; set; }
}
