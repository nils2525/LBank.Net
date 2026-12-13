using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using LBank.Net.Objects.Internal;
using LBank.Net.Objects.Sockets;
using System.Collections.Generic;
using System.Text.Json;

namespace LBank.Net.Clients.MessageHandlers
{
    internal class LBankSocketV3MessageHandler : JsonSocketMessageHandler
    {
        // The data object of an update also contains a `t` property (its timestamp), so only accept topic names
        private static readonly HashSet<string?> _topics = ["tick", "trade", "depth", "kline"];

        public override JsonSerializerOptions Options { get; } = LBankExchange._serializerContext;

        public LBankSocketV3MessageHandler()
        {
            AddTopicMapping<LBankV3SocketUpdate>(x => x.Topic.Parameters.Symbols.Length == 0 ? null : x.Topic.Parameters.Symbols[0]);
            // Confirmations name one pair each; unsubscribe confirmations are matched by channel and pair
            AddTopicMapping<LBankV3SocketResponse>(x => x.Topic == null || x.Topic.Parameters.Symbols.Length == 0
                ? null
                : LBankV3Query.GetConfirmationTopic(x.Topic.Category, x.Topic.Topic, x.Topic.Parameters.Symbols[0]));
        }

        protected override MessageTypeDefinition[] TypeEvaluators { get; } = [

            // Subscribe confirmation, one per pair, routed by request id
            new MessageTypeDefinition {
                Fields = [
                    new PropertyFieldReference("op") { Depth = 2 },
                    new PropertyFieldReference("tid"),
                ],
                TypeIdentifierCallback = x => x.FieldValue("op") + x.FieldValue("tid"),
            },

            // Some per-pair rejections put op beside tid instead of inside data. Route them
            // before the channel update below, even when tps echoes the entire batch.
            new MessageTypeDefinition {
                Fields = [
                    new PropertyFieldReference("op").WithEqualConstraint("sub"),
                    new PropertyFieldReference("tid"),
                ],
                TypeIdentifierCallback = x => "sub" + x.FieldValue("tid"),
            },

            // Unsubscribe confirmation, sent without request id
            new MessageTypeDefinition {
                Fields = [
                    new PropertyFieldReference("op") { Depth = 2 }.WithEqualConstraint("unsub"),
                ],
                StaticIdentifier = "unsub",
            },

            new MessageTypeDefinition {
                ForceIfFound = true,
                Fields = [
                    new PropertyFieldReference("op").WithEqualConstraint("ping"),
                ],
                StaticIdentifier = "ping",
            },

            new MessageTypeDefinition {
                Fields = [
                    new PropertyFieldReference("ch") { Depth = 2 },
                    new PropertyFieldReference("t") { Depth = 2 }.WithFilterConstraint(_topics),
                ],
                TypeIdentifierCallback = x => x.FieldValue("ch") + x.FieldValue("t"),
            },
        ];
    }
}
