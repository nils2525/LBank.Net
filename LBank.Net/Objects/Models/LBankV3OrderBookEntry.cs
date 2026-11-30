using System.Text.Json.Serialization;
using CryptoExchange.Net.Interfaces;

namespace LBank.Net.Objects.Models;

/// <summary>
/// V3 API order book entry
/// </summary>
public record LBankV3OrderBookEntry : ISymbolOrderBookEntry
{
    /// <summary>
    /// ["<c>price</c>"] Price
    /// </summary>
    [JsonPropertyName("price")]
    public decimal Price { get; set; }
    /// <summary>
    /// ["<c>quantity</c>"] Quantity
    /// </summary>
    [JsonPropertyName("quantity")]
    public decimal Quantity { get; set; }
}
