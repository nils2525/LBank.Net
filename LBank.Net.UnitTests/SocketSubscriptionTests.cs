using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Testing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using System;
using System.Text.Json;
using System.Threading.Tasks;
using LBank.Net.Clients;
using LBank.Net.Objects.Models;
using LBank.Net.Objects.Options;

namespace LBank.Net.UnitTests
{
    [TestFixture]
    public class SocketSubscriptionTests
    {
        [Test]
        public async Task ValidateSubscriptions()
        {
            var logger = new LoggerFactory();
            logger.AddProvider(new TraceLoggerProvider());

            var client = new LBankSocketClient(Options.Create(new LBankSocketOptions
            {
                ApiCredentials = new LBankCredentials("123", "456"),
                OutputOriginalData = true
            }), logger);

            var tester = new SocketSubscriptionValidator<LBankSocketClient>(client, "Subscriptions/Spot", "wss://www.lbank.com/old-wss/ccws/ws/V3/");
            await tester.ValidateAsync<LBankKlineUpdate>((client, handler) => client.SpotApi.SubscribeToKlineUpdatesAsync("eth_usdt", Enums.StreamKlineInterval.OneDay, handler), "Klines", nestedJsonProperty: "kbar");
            await tester.ValidateAsync<LBankOrderBookUpdate>((client, handler) => client.SpotApi.SubscribeToOrderBookUpdatesAsync("eth_usdt", 100, handler), "OrderBook", nestedJsonProperty: "depth");
            await tester.ValidateAsync<LBankTradeUpdate>((client, handler) => client.SpotApi.SubscribeToTradeUpdatesAsync("eth_usdt", handler), "Trades", nestedJsonProperty: "trade");
            await tester.ValidateAsync<LBankTickerUpdate>((client, handler) => client.SpotApi.SubscribeToTickerUpdatesAsync("eth_usdt", handler), "Ticker", nestedJsonProperty: "tick");
        }

        [Test]
        public async Task ValidateV3Subscriptions()
        {
            var logger = new LoggerFactory();
            logger.AddProvider(new TraceLoggerProvider());

            var client = new LBankSocketClient(Options.Create(new LBankSocketOptions
            {
                OutputOriginalData = true
            }), logger);

            var tester = new SocketSubscriptionValidator<LBankSocketClient>(client, "Subscriptions/V3", "wss://openapi.lbank.com/wss/openapi/public");
            await tester.ValidateAsync<LBankV3TickerUpdate>((client, handler) => client.V3Api.SubscribeToTickerUpdatesAsync(Enums.Category.Linear, ["BTCUSDT"], handler), "Ticker", nestedJsonProperty: "data");
            await tester.ValidateAsync<LBankV3TradeUpdate>((client, handler) => client.V3Api.SubscribeToTradeUpdatesAsync(Enums.Category.Linear, ["BTCUSDT"], handler), "Trades", nestedJsonProperty: "data");
            await tester.ValidateAsync<LBankV3OrderBookUpdate>((client, handler) => client.V3Api.SubscribeToOrderBookUpdatesAsync(Enums.Category.Spot, ["eth_usdt"], 25, handler), "OrderBook", nestedJsonProperty: "data");
        }

        [Test]
        public async Task V3MixedBatchReturnsTheRejectedPair()
        {
            // Sanitized LBank spot replies from 2026-12-13. Rejections echo the whole batch
            // with a root op, while each accepted pair has its own confirmation with data.op.
            using var client = new LBankSocketClient(options => options.RequestTimeout = TimeSpan.FromSeconds(2));
            var socket = TestHelpers.ConfigureSocketClient(client, "wss://openapi.lbank.com/wss/openapi/public");
            var sent = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
            socket.OnMessageSend += message => sent.TrySetResult(message);

            var subscription = client.V3Api.SubscribeToTradeUpdatesAsync(Enums.Category.Spot, ["btc_usdt", "safe_usdt"], _ => { });
            using var request = JsonDocument.Parse(await sent.Task.WaitAsync(TimeSpan.FromSeconds(5)));
            var tid = request.RootElement.GetProperty("tid").GetString();
            socket.InvokeMessage($$$"""{"data":{"code":1703407,"message":"ip blocked: client ip 192.0.2.1 not in whitelist for channel=spot, symbol=safe_usdt"},"op":"sub","tid":"{{{tid}}}","tps":{"ch":"spot","p":{"pairs":["btc_usdt","safe_usdt"]},"t":"trade"}}""");
            socket.InvokeMessage($$$"""{"data":{"op":"sub","code":200,"message":"success"},"tid":"{{{tid}}}","tps":{"ch":"spot","p":{"pairs":["btc_usdt"]},"t":"trade"}}""");

            var result = await subscription;
            Assert.That(result.Error, Is.TypeOf<ServerError>(), "The exchange answered both symbols.");
            Assert.That(result.Error.ErrorCode, Is.EqualTo("1703407"));
            Assert.That(result.Error.Message, Does.EndWith("symbol=safe_usdt"));
        }

        [TestCase]
        public async Task ValidateConcurrentSpotSubscriptions()
        {
            var logger = new LoggerFactory();
            logger.AddProvider(new TraceLoggerProvider());

            var client = new LBankSocketClient(Options.Create(new LBankSocketOptions
            {
                ApiCredentials = new LBankCredentials("123", "456"),
                OutputOriginalData = true
            }), logger);

            var tester = new SocketSubscriptionValidator<LBankSocketClient>(client, "Subscriptions/Spot", "wss://www.lbank.com/old-wss/ccws/ws/V3/", "kbar");
            await tester.ValidateConcurrentAsync<LBankKlineUpdate>(
                (client, handler) => client.SpotApi.SubscribeToKlineUpdatesAsync("eth_usdt", Enums.StreamKlineInterval.OneDay, handler),
                (client, handler) => client.SpotApi.SubscribeToKlineUpdatesAsync("eth_usdt", Enums.StreamKlineInterval.OneHour, handler),
                "Concurrent");
        }
    }
}
