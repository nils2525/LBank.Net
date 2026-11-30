using CryptoExchange.Net;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.SharedApis;
using LBank.Net.Clients.MessageHandlers;
using LBank.Net.Interfaces.Clients.V3Api;
using LBank.Net.Objects.Internal;
using LBank.Net.Objects.Options;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace LBank.Net.Clients.V3Api
{
    /// <inheritdoc cref="ILBankRestClientV3Api" />
    internal partial class LBankRestClientV3Api : RestApiClient<LBankEnvironment, LBankAuthenticationProvider, LBankCredentials>, ILBankRestClientV3Api
    {
        #region fields
        protected override ErrorMapping ErrorMapping => LBankErrors.Errors;

        /// <inheritdoc />
        protected override IRestMessageHandler MessageHandler { get; } = new LBankRestV3MessageHandler(LBankErrors.Errors);
        #endregion

        #region Api clients
        /// <inheritdoc />
        public ILBankRestClientV3ApiExchangeData ExchangeData { get; }
        /// <inheritdoc />
        public string ExchangeName => "LBank";
        #endregion

        #region constructor/destructor
        internal LBankRestClientV3Api(ILoggerFactory? loggerFactory, HttpClient? httpClient, LBankRestOptions options)
            : base(loggerFactory, LBankExchange.Metadata.Id, httpClient, options.Environment.RestClientV3ApiAddress, options, options.V3Options)
        {
            RequestBodyFormat = RequestBodyFormat.Json;
            ParameterPositions[HttpMethod.Post] = HttpMethodParameterPosition.InBody;

            ExchangeData = new LBankRestClientV3ApiExchangeData(this);
        }
        #endregion

        /// <inheritdoc />
        protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(LBankExchange._serializerContext);

        /// <inheritdoc />
        protected override LBankAuthenticationProvider CreateAuthenticationProvider(LBankCredentials credentials)
            => new LBankAuthenticationProvider(credentials);

        internal async Task<HttpResult<T>> SendAsync<T>(RequestDefinition definition, Parameters? parameters, CancellationToken cancellationToken, int? weight = null)
        {
            // Every V3 request, including public ones, is rejected without a nanosecond `ex-timestamp` header
            var timestamp = DateTime.UtcNow.Add(TimeOffsetManager.GetRestOffset(ClientName) ?? TimeSpan.Zero);
            var headers = new Dictionary<string, string>
            {
                { "ex-timestamp", DateTimeConverter.ConvertToNanoseconds(timestamp)!.Value.ToString(CultureInfo.InvariantCulture) }
            };

            var result = await base.SendAsync<LBankV3Response<T>>(definition, parameters, cancellationToken, headers, weight).ConfigureAwait(false);
            if (!result.Success)
                return HttpResult.Fail<T>(result);

            return HttpResult.Ok(result, result.Data.Data!);
        }

        /// <inheritdoc />
        protected override Task<HttpResult<DateTime>> GetServerTimestampAsync()
            => ExchangeData.GetServerTimeAsync();

        /// <inheritdoc />
        public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null)
            => LBankExchange.FormatV3Symbol(baseAsset, quoteAsset, tradingMode, deliverDate);
    }
}
