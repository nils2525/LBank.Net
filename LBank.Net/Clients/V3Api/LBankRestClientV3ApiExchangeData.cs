using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using CryptoExchange.Net.Objects;
using LBank.Net.Enums;
using LBank.Net.Interfaces.Clients.V3Api;
using LBank.Net.Objects.Internal;
using LBank.Net.Objects.Models;

namespace LBank.Net.Clients.V3Api
{
    /// <inheritdoc />
    internal class LBankRestClientV3ApiExchangeData : ILBankRestClientV3ApiExchangeData
    {
        private readonly LBankRestClientV3Api _baseClient;
        private static readonly RequestDefinitionCache _definitions = new RequestDefinitionCache();

        internal LBankRestClientV3ApiExchangeData(LBankRestClientV3Api baseClient)
        {
            _baseClient = baseClient;
        }

        #region Get Server Time

        /// <inheritdoc />
        public async Task<HttpResult<DateTime>> GetServerTimeAsync(CancellationToken ct = default)
        {
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/api/v3/market/time", LBankExchange.RateLimiter.RestApiV3, 1, false,
                preventCaching: true,
                preventRequestCoalescing: true);
            var result = await _baseClient.SendAsync<LBankV3ServerTime>(request, null, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<DateTime>(result);

            return HttpResult.Ok(result, result.Data.ServerTime);
        }

        #endregion

        #region Get Symbols

        /// <inheritdoc />
        public async Task<HttpResult<LBankV3Symbol[]>> GetSymbolsAsync(Category category, string? symbol = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(LBankExchange._parameterSerializationSettings);
            parameters.Add("category", category);
            parameters.Add("symbol", symbol);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/api/v3/market/symbols", LBankExchange.RateLimiter.RestApiV3, 1, false);
            var result = await _baseClient.SendAsync<LBankV3List<LBankV3Symbol>>(request, parameters, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<LBankV3Symbol[]>(result);

            return HttpResult.Ok(result, result.Data.List);
        }

        #endregion

        #region Get Tickers

        /// <inheritdoc />
        public async Task<HttpResult<LBankV3Ticker[]>> GetTickersAsync(Category category, IEnumerable<string>? symbols = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(LBankExchange._parameterSerializationSettings);
            parameters.Add("category", category);
            parameters.AddArray("symbols", symbols);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/api/v3/market/tickers", LBankExchange.RateLimiter.RestApiV3, 1, false);
            var result = await _baseClient.SendAsync<LBankV3List<LBankV3Ticker>>(request, parameters, ct).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<LBankV3Ticker[]>(result);

            return HttpResult.Ok(result, result.Data.List);
        }

        #endregion

        #region Get All Tickers

        /// <inheritdoc />
        public async Task<HttpResult<LBankV3FullTickers>> GetAllTickersAsync(Category category, CancellationToken ct = default)
        {
            var parameters = new Parameters(LBankExchange._parameterSerializationSettings);
            parameters.Add("category", category);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/api/v3/market/tickers-full", LBankExchange.RateLimiter.RestApiV3, 1, false);
            return await _baseClient.SendAsync<LBankV3FullTickers>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion

        #region Get Order Book

        /// <inheritdoc />
        public async Task<HttpResult<LBankV3OrderBook>> GetOrderBookAsync(Category category, string symbol, int? depth = null, CancellationToken ct = default)
        {
            var parameters = new Parameters(LBankExchange._parameterSerializationSettings);
            parameters.Add("category", category);
            parameters.Add("symbol", symbol);
            parameters.Add("depth", depth);
            var request = _definitions.GetOrCreate(HttpMethod.Post, _baseClient.BaseAddress, "/api/v3/market/depth", LBankExchange.RateLimiter.RestApiV3, 1, false);
            return await _baseClient.SendAsync<LBankV3OrderBook>(request, parameters, ct).ConfigureAwait(false);
        }

        #endregion
    }
}
