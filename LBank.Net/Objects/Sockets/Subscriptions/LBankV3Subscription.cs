using CryptoExchange.Net;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using LBank.Net.Enums;
using LBank.Net.Objects.Internal;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;

namespace LBank.Net.Objects.Sockets.Subscriptions
{
    /// <inheritdoc />
    internal class LBankV3Subscription<T> : Subscription
    {
        private readonly SocketApiClient _client;
        private readonly Category _category;
        private readonly string _topic;
        private readonly string[] _symbols;
        private readonly int? _depth;
        private readonly Func<T, DateTime> _getTimestamp;
        private readonly Action<DataEvent<T>> _handler;
        private readonly bool _firstUpdateIsSnapshot;
        private readonly HashSet<string> _snapshotReceived = new HashSet<string>(StringComparer.Ordinal);
        private readonly object _snapshotLock = new object();

        /// <summary>
        /// ctor
        /// </summary>
        public LBankV3Subscription(
            ILogger logger,
            SocketApiClient client,
            Category category,
            string topic,
            string[] symbols,
            int? depth,
            Func<T, DateTime> getTimestamp,
            Action<DataEvent<T>> handler,
            bool firstUpdateIsSnapshot) : base(logger, false)
        {
            _client = client;
            _category = category;
            _topic = topic;
            _symbols = symbols;
            _depth = depth;
            _getTimestamp = getTimestamp;
            _handler = handler;
            _firstUpdateIsSnapshot = firstUpdateIsSnapshot;

            IndividualSubscriptionCount = symbols.Length;
            MessageRouter = MessageRouter.CreateForEvent<LBankV3SocketUpdate<T>>(EnumConverter.GetString(category) + topic, symbols, DoHandleMessage);
        }

        /// <inheritdoc />
        protected override Query? GetSubQuery(SocketConnection connection) => new LBankV3Query(_client, CreateRequest("sub"));

        /// <inheritdoc />
        protected override Query? GetUnsubQuery(SocketConnection connection) => new LBankV3Query(_client, CreateRequest("unsub"));

        /// <inheritdoc />
        public override void DoHandleReset()
        {
            // A resubscription starts with a new snapshot for every symbol
            lock (_snapshotLock)
                _snapshotReceived.Clear();
        }

        private LBankV3SocketRequest CreateRequest(string operation)
        {
            return new LBankV3SocketRequest
            {
                Operation = operation,
                Id = ExchangeHelpers.NextId().ToString(),
                Timestamp = DateTimeConverter.ConvertToMilliseconds(DateTime.UtcNow)!.Value,
                Topics = [
                    new LBankV3SocketTopic
                    {
                        Topic = _topic,
                        Category = _category,
                        Parameters = new LBankV3SocketTopicParameters
                        {
                            Symbols = _symbols,
                            Depth = _depth
                        }
                    }
                ]
            };
        }

        private SocketUpdateType GetUpdateType(string symbol)
        {
            if (!_firstUpdateIsSnapshot)
                return SocketUpdateType.Update;

            lock (_snapshotLock)
                return _snapshotReceived.Add(symbol) ? SocketUpdateType.Snapshot : SocketUpdateType.Update;
        }

        /// <inheritdoc />
        public CallResult DoHandleMessage(SocketConnection connection, DateTime receiveTime, string? originalData, LBankV3SocketUpdate<T> message)
        {
            _client.UpdateTimeOffset(message.Timestamp);

            var symbol = message.Topic.Parameters.Symbols.Length == 0 ? null : message.Topic.Parameters.Symbols[0];
            _handler.Invoke(
                new DataEvent<T>(LBankExchange.Metadata.Id, message.Data, receiveTime, originalData)
                    .WithUpdateType(symbol == null ? SocketUpdateType.Update : GetUpdateType(symbol))
                    .WithStreamId(_topic)
                    .WithSymbol(symbol)
                    .WithDataTimestamp(_getTimestamp(message.Data), _client.GetTimeOffset())
                );
            return CallResult.Ok();
        }
    }
}
