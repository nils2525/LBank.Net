using System;
using System.Text.Json.Serialization;
using LBank.Net.Enums;

namespace LBank.Net.Objects.Models;

/// <summary>
/// V3 API symbol info
/// </summary>
public record LBankV3Symbol
{
    /// <summary>
    /// ["<c>symbol</c>"] Symbol name, for example `btc_usdt` for spot or `BTCUSDT` for linear futures
    /// </summary>
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>symbolName</c>"] Display name
    /// </summary>
    [JsonPropertyName("symbolName")]
    public string SymbolName { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>category</c>"] Market category
    /// </summary>
    [JsonPropertyName("category")]
    public Category Category { get; set; }
    /// <summary>
    /// ["<c>baseCoin</c>"] Base asset
    /// </summary>
    [JsonPropertyName("baseCoin")]
    public string BaseAsset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>quoteCoin</c>"] Quote asset
    /// </summary>
    [JsonPropertyName("quoteCoin")]
    public string QuoteAsset { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>buyLimitPriceRatio</c>"] Buy limit price ratio
    /// </summary>
    [JsonPropertyName("buyLimitPriceRatio")]
    public decimal? BuyLimitPriceRatio { get; set; }
    /// <summary>
    /// ["<c>sellLimitPriceRatio</c>"] Sell limit price ratio
    /// </summary>
    [JsonPropertyName("sellLimitPriceRatio")]
    public decimal? SellLimitPriceRatio { get; set; }
    /// <summary>
    /// ["<c>minOrderQty</c>"] Minimum order quantity in base asset
    /// </summary>
    [JsonPropertyName("minOrderQty")]
    public decimal MinOrderQuantity { get; set; }
    /// <summary>
    /// ["<c>maxOrderQty</c>"] Maximum order quantity in base asset
    /// </summary>
    [JsonPropertyName("maxOrderQty")]
    public decimal MaxOrderQuantity { get; set; }
    /// <summary>
    /// ["<c>minOrderAmount</c>"] Minimum order value in quote asset
    /// </summary>
    [JsonPropertyName("minOrderAmount")]
    public decimal? MinOrderValue { get; set; }
    /// <summary>
    /// ["<c>maxOrderAmount</c>"] Maximum order value in quote asset
    /// </summary>
    [JsonPropertyName("maxOrderAmount")]
    public decimal? MaxOrderValue { get; set; }
    /// <summary>
    /// ["<c>pricePrecision</c>"] Price increment, for example `0.01`
    /// </summary>
    [JsonPropertyName("pricePrecision")]
    public decimal PriceStep { get; set; }
    /// <summary>
    /// ["<c>quantityPrecision</c>"] Quantity increment, for example `0.0001`
    /// </summary>
    [JsonPropertyName("quantityPrecision")]
    public decimal QuantityStep { get; set; }
    /// <summary>
    /// ["<c>status</c>"] Listing status
    /// </summary>
    [JsonPropertyName("status")]
    public SymbolStatus Status { get; set; }
    /// <summary>
    /// ["<c>makerFeeRate</c>"] Maker fee rate
    /// </summary>
    [JsonPropertyName("makerFeeRate")]
    public decimal? MakerFeeRate { get; set; }
    /// <summary>
    /// ["<c>takerFeeRate</c>"] Taker fee rate
    /// </summary>
    [JsonPropertyName("takerFeeRate")]
    public decimal? TakerFeeRate { get; set; }
    /// <summary>
    /// ["<c>state</c>"] Current trading state
    /// </summary>
    [JsonPropertyName("state")]
    public TradingState State { get; set; }
    /// <summary>
    /// ["<c>lastDateTime</c>"] The next scheduled state change: the closing time while trading, or the next opening time while closed. Null when the symbol has no scheduled closures.
    /// </summary>
    [JsonPropertyName("lastDateTime")]
    public DateTime? NextStateChangeTime { get; set; }
}
