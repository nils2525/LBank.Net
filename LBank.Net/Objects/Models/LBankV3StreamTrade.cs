using System;
using System.Text.Json.Serialization;
using LBank.Net.Enums;

namespace LBank.Net.Objects.Models;

/// <summary>
/// V3 API trade of a trade stream update
/// </summary>
public record LBankV3StreamTrade
{
    /// <summary>
    /// ["<c>i</c>"] Trade id
    /// </summary>
    [JsonPropertyName("i")]
    public string Id { get; set; } = string.Empty;
    /// <summary>
    /// ["<c>d</c>"] Taker side. Live trades print `s` at the best bid and `b` at the best ask.
    /// </summary>
    [JsonPropertyName("d")]
    public OrderSide Side { get; set; }
    /// <summary>
    /// ["<c>p</c>"] Price
    /// </summary>
    [JsonPropertyName("p")]
    public decimal Price { get; set; }
    /// <summary>
    /// ["<c>z</c>"] Quantity in base asset
    /// </summary>
    [JsonPropertyName("z")]
    public decimal Quantity { get; set; }
    /// <summary>
    /// ["<c>v</c>"] Trade value in quote asset
    /// </summary>
    [JsonPropertyName("v")]
    public decimal QuoteQuantity { get; set; }
    /// <summary>
    /// ["<c>t</c>"] Trade timestamp
    /// </summary>
    [JsonPropertyName("t")]
    public DateTime Timestamp { get; set; }
}
