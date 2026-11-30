using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using LBank.Net.Enums;
using LBank.Net.Objects.Internal;
using System;
using System.Linq;

namespace LBank.Net.Objects.Sockets
{
    internal class LBankV3Query : Query<LBankV3SocketResponse>
    {
        // Unsubscribe confirmations normally arrive within a few hundred milliseconds, but not every pair is confirmed
        private static readonly TimeSpan _unsubscribeTimeout = TimeSpan.FromSeconds(5);

        private readonly SocketApiClient _client;

        public LBankV3Query(SocketApiClient client, LBankV3SocketRequest request) : base(request, false, 1)
        {
            _client = client;

            if (request.Operation == "unsub")
            {
                // Unsubscribe confirmations carry no request id; match them by channel and pair instead. The server
                // confirms after the last update of the released pairs, so waiting for the first confirmation keeps
                // the subscription routed until its in-flight updates have arrived.
                var topic = request.Topics[0];
                MessageRouter = MessageRouter.Create(topic.Parameters.Symbols
                    .Select(symbol => MessageRoute.CreateForQuery<LBankV3SocketResponse>("unsub", GetConfirmationTopic(topic.Category, topic.Topic, symbol), HandleResponse))
                    .ToArray());
                RequiredResponses = 1;
                TimeoutBehavior = TimeoutBehavior.Succeed;
                RequestTimeout = _unsubscribeTimeout;
                return;
            }

            // The server confirms every subscribed pair separately with the request id
            MessageRouter = MessageRouter.CreateForQuery<LBankV3SocketResponse>(request.Operation + request.Id, HandleResponse);
            RequiredResponses = request.Topics.Sum(x => x.Parameters.Symbols.Length);
        }

        /// <summary>
        /// The topic of a confirmation message: the channel and the confirmed pair
        /// </summary>
        public static string GetConfirmationTopic(Category category, string topic, string symbol)
            => EnumConverter.GetString(category) + topic + symbol;

        /// <inheritdoc />
        public override bool Handle(string typeIdentifier, string? topicFilter, SocketConnection connection, DateTime receiveTime, string? originalData, object message)
        {
            var handled = base.Handle(typeIdentifier, topicFilter, connection, receiveTime, originalData, message);
            // After a rejected pair the base stops routing the remaining confirmations of this request but still counts
            // them, so claim them to keep them from being reported as unmatched messages
            return handled || Result?.Success == false;
        }

        private CallResult<LBankV3SocketResponse> HandleResponse(SocketConnection connection, DateTime receiveTime, string? originalData, LBankV3SocketResponse message)
        {
            if (message.Data.Code != 200)
                return CallResult<LBankV3SocketResponse>.Fail(new ServerError(message.Data.Code.ToString(), _client.GetErrorInfo(message.Data.Code, message.Data.Message)), originalData);

            return CallResult<LBankV3SocketResponse>.Ok(message, originalData);
        }
    }
}
