using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace LBank.Net.Enums;

/// <summary>
/// V3 API market category
/// </summary>
[JsonConverter(typeof(EnumConverter<Category>))]
public enum Category
{
    /// <summary>
    /// ["<c>spot</c>"] Spot
    /// </summary>
    [Map("spot")]
    Spot,
    /// <summary>
    /// ["<c>linear</c>"] USDT-margined perpetual futures
    /// </summary>
    [Map("linear")]
    Linear
}
