using CryptoExchange.Net.Interfaces.Clients;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using LBank.Net.Enums;
using LBank.Net.Objects.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace LBank.Net.Interfaces.Clients.V3Api
{
    /// <summary>
    /// LBank V3 public streams, serving the spot and linear futures markets through the <see cref="Category"/> parameter.
    /// The server accepts up to 10 symbols per subscription request, even though the documentation states 30.
    /// </summary>
    public interface ILBankSocketClientV3Api : ISocketApiClient<LBankCredentials>, IDisposable
    {
        /// <summary>
        /// Subscribe to ticker updates. Spot updates carry no best bid/ask.
        /// <para><a href="https://www.lbank.com/apidocs/websocket/public/ticker" /></para>
        /// </summary>
        /// <param name="category">Market category</param>
        /// <param name="symbols">The symbols to subscribe to, at most 10, for example `btc_usdt` for spot or `BTCUSDT` for linear futures</param>
        /// <param name="onMessage">The data handler</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected and to unsubscribe</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(Category category, IEnumerable<string> symbols, Action<DataEvent<LBankV3TickerUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to trade updates. The first update for a symbol after (re)subscribing has update type <see cref="SocketUpdateType.Snapshot"/> and contains up to 50 recent trades.
        /// <para><a href="https://www.lbank.com/apidocs/websocket/public/recent-trades" /></para>
        /// </summary>
        /// <param name="category">Market category</param>
        /// <param name="symbols">The symbols to subscribe to, at most 10, for example `btc_usdt` for spot or `BTCUSDT` for linear futures</param>
        /// <param name="onMessage">The data handler</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected and to unsubscribe</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(Category category, IEnumerable<string> symbols, Action<DataEvent<LBankV3TradeUpdate>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to order book updates. Every update is a snapshot of the best levels.
        /// <para><a href="https://www.lbank.com/apidocs/websocket/public/order-book" /></para>
        /// </summary>
        /// <param name="category">Market category</param>
        /// <param name="symbols">The symbols to subscribe to, at most 10, for example `btc_usdt` for spot or `BTCUSDT` for linear futures</param>
        /// <param name="depth">Number of levels per side: 25 for linear futures; 25, 50, 100 or 200 for spot</param>
        /// <param name="onMessage">The data handler</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected and to unsubscribe</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(Category category, IEnumerable<string> symbols, int depth, Action<DataEvent<LBankV3OrderBookUpdate>> onMessage, CancellationToken ct = default);
    }
}
