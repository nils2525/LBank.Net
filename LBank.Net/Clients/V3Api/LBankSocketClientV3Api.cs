using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using LBank.Net.Clients.MessageHandlers;
using LBank.Net.Enums;
using LBank.Net.Interfaces.Clients.V3Api;
using LBank.Net.Objects.Models;
using LBank.Net.Objects.Options;
using LBank.Net.Objects.Sockets.Subscriptions;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;

namespace LBank.Net.Clients.V3Api
{
    /// <summary>
    /// Client providing access to the LBank V3 public websocket Api
    /// </summary>
    internal partial class LBankSocketClientV3Api : SocketApiClient<LBankEnvironment, LBankAuthenticationProvider, LBankCredentials>, ILBankSocketClientV3Api
    {
        // Larger subscribe requests are answered with an empty object and repeated rejections close the connection
        private const int MaxSymbolsPerRequest = 10;

        #region fields
        protected override ErrorMapping ErrorMapping => LBankErrors.Errors;
        #endregion

        #region constructor/destructor

        /// <summary>
        /// ctor
        /// </summary>
        internal LBankSocketClientV3Api(ILoggerFactory? loggerFactory, LBankSocketOptions options) :
            base(loggerFactory, LBankExchange.Metadata.Id, options.Environment.SocketClientV3ApiAddress!, options, options.V3Options)
        {
            AddSystemSubscription(new LBankV3PingSubscription(_logger));
            AddSystemSubscription(new LBankV3UnsubscribeConfirmationSubscription(_logger));
        }
        #endregion

        /// <inheritdoc />
        protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(LBankExchange._serializerContext);
        /// <inheritdoc />
        public override ISocketMessageHandler CreateMessageConverter(WebSocketMessageType messageType) => new LBankSocketV3MessageHandler();

        /// <inheritdoc />
        protected override LBankAuthenticationProvider CreateAuthenticationProvider(LBankCredentials credentials)
            => new LBankAuthenticationProvider(credentials);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(Category category, IEnumerable<string> symbols, Action<DataEvent<LBankV3TickerUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeV3Async(category, "tick", symbols, null, static x => x.Timestamp, onMessage, false, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(Category category, IEnumerable<string> symbols, Action<DataEvent<LBankV3TradeUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeV3Async(category, "trade", symbols, null, static x => x.Timestamp, onMessage, true, ct);

        /// <inheritdoc />
        public Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(Category category, IEnumerable<string> symbols, int depth, Action<DataEvent<LBankV3OrderBookUpdate>> onMessage, CancellationToken ct = default)
            => SubscribeV3Async(category, "depth", symbols, depth, static x => x.Timestamp, onMessage, false, ct);

        private async Task<WebSocketResult<UpdateSubscription>> SubscribeV3Async<T>(
            Category category,
            string topic,
            IEnumerable<string> symbols,
            int? depth,
            Func<T, DateTime> getTimestamp,
            Action<DataEvent<T>> onMessage,
            bool firstUpdateIsSnapshot,
            CancellationToken ct)
        {
            var symbolArray = symbols.ToArray();
            if (symbolArray.Length == 0 || symbolArray.Length > MaxSymbolsPerRequest)
                throw new ArgumentException($"Between 1 and {MaxSymbolsPerRequest} symbols are allowed per subscription, received {symbolArray.Length}", nameof(symbols));

            var subscription = new LBankV3Subscription<T>(_logger, this, category, topic, symbolArray, depth, getTimestamp, onMessage, firstUpdateIsSnapshot);
            return await SubscribeAsync(BaseAddress, subscription, ct).ConfigureAwait(false);
        }

        /// <inheritdoc />
        public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null)
            => LBankExchange.FormatV3Symbol(baseAsset, quoteAsset, tradingMode, deliverDate);
    }
}
