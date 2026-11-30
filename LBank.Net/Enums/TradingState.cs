using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace LBank.Net.Enums;

/// <summary>
/// V3 API trading state of a symbol
/// </summary>
[JsonConverter(typeof(EnumConverter<TradingState>))]
public enum TradingState
{
    /// <summary>
    /// ["<c>0</c>"] Trading is closed, for example outside the scheduled trading hours
    /// </summary>
    [Map("0")]
    Closed,
    /// <summary>
    /// ["<c>1</c>"] Trading
    /// </summary>
    [Map("1")]
    Trading
}
