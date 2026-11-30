using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace LBank.Net.Enums;

/// <summary>
/// V3 API symbol listing status
/// </summary>
[JsonConverter(typeof(EnumConverter<SymbolStatus>))]
public enum SymbolStatus
{
    /// <summary>
    /// ["<c>online</c>"] Listed
    /// </summary>
    [Map("online")]
    Online,
    /// <summary>
    /// ["<c>offline</c>"] Not listed
    /// </summary>
    [Map("offline")]
    Offline
}
