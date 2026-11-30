using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CryptoExchange.Net.Objects;
using LBank.Net.Enums;
using LBank.Net.Objects.Models;

namespace LBank.Net.Interfaces.Clients.V3Api
{
    /// <summary>
    /// LBank V3 exchange data endpoints. Exchange data includes market data (tickers, order books, etc) and system status.
    /// </summary>
    public interface ILBankRestClientV3ApiExchangeData
    {
        /// <summary>
        /// Get server timestamp
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.lbank.com/apidocs/api-reference/market-data/get-server-time" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/market/time<br />
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DateTime>> GetServerTimeAsync(CancellationToken ct = default);

        /// <summary>
        /// Get symbol info
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.lbank.com/apidocs/api-reference/market-data/get-instruments" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/market/symbols<br />
        /// </para>
        /// </summary>
        /// <param name="category">["<c>category</c>"] Market category</param>
        /// <param name="symbol">["<c>symbol</c>"] Filter by symbol, for example `btc_usdt` for spot or `BTCUSDT` for linear futures</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<LBankV3Symbol[]>> GetSymbolsAsync(Category category, string? symbol = null, CancellationToken ct = default);

        /// <summary>
        /// Get tickers for specific symbols
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.lbank.com/apidocs/api-reference/market-data/get-tickers" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/market/tickers<br />
        /// </para>
        /// </summary>
        /// <param name="category">["<c>category</c>"] Market category</param>
        /// <param name="symbols">["<c>symbols</c>"] Up to 100 symbols, for example `btc_usdt` for spot or `BTCUSDT` for linear futures. When empty up to 100 symbols of the category are returned.</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<LBankV3Ticker[]>> GetTickersAsync(Category category, IEnumerable<string>? symbols = null, CancellationToken ct = default);

        /// <summary>
        /// Get tickers for all symbols in a category. Spot tickers carry no best bid/ask.
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.lbank.com/apidocs/api-reference/market-data/get-all-tickers" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/market/tickers-full<br />
        /// </para>
        /// </summary>
        /// <param name="category">["<c>category</c>"] Market category</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<LBankV3FullTickers>> GetAllTickersAsync(Category category, CancellationToken ct = default);

        /// <summary>
        /// Get the order book for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.lbank.com/apidocs/api-reference/market-data/get-order-book" /><br />
        /// Endpoint:<br />
        /// POST /api/v3/market/depth<br />
        /// </para>
        /// </summary>
        /// <param name="category">["<c>category</c>"] Market category</param>
        /// <param name="symbol">["<c>symbol</c>"] The symbol, for example `btc_usdt` for spot or `BTCUSDT` for linear futures</param>
        /// <param name="depth">["<c>depth</c>"] Number of levels per side, max 200, default 5</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<LBankV3OrderBook>> GetOrderBookAsync(Category category, string symbol, int? depth = null, CancellationToken ct = default);
    }
}
