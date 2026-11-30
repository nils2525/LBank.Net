using System.Text.Json.Serialization;
using LBank.Net.Enums;

namespace LBank.Net.Objects.Models;

/// <summary>
/// V3 API tickers of all symbols in a category
/// </summary>
public record LBankV3FullTickers
{
    /// <summary>
    /// ["<c>category</c>"] Market category
    /// </summary>
    [JsonPropertyName("category")]
    public Category Category { get; set; }
    /// <summary>
    /// ["<c>type</c>"] Contract type label, for example `PERPETUAL`. The live API also returns `PERPETUAL` for the spot category.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }
    /// <summary>
    /// ["<c>list</c>"] Tickers
    /// </summary>
    [JsonPropertyName("list")]
    public LBankV3FullTicker[] Tickers { get; set; } = [];
}
