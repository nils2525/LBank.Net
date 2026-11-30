using CryptoExchange.Net;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using LBank.Net.Objects.Internal;
using Microsoft.Extensions.Logging;
using System;

namespace LBank.Net.Objects.Sockets.Subscriptions
{
    /// <summary>
    /// Answers the server heartbeat of the V3 websocket, which is sent every 30 seconds
    /// </summary>
    internal class LBankV3PingSubscription : SystemSubscription
    {
        public LBankV3PingSubscription(ILogger logger) : base(logger, false)
        {
            MessageRouter = MessageRouter.CreateForEvent<LBankV3Heartbeat>("ping", HandlePing);
        }

        private CallResult? HandlePing(SocketConnection connection, DateTime time, string? originalData, LBankV3Heartbeat message)
        {
            // A ping that arrives while the connection is closing needs no answer, and sending one would fail
            if (connection.Status == SocketStatus.Closing || connection.Status == SocketStatus.Closed || connection.Status == SocketStatus.Disposed)
                return CallResult.Ok();

            _ = connection.SendAsync(ExchangeHelpers.NextId(), new LBankV3Heartbeat { Operation = "pong", Timestamp = message.Timestamp }, 1);
            return CallResult.Ok();
        }
    }
}
