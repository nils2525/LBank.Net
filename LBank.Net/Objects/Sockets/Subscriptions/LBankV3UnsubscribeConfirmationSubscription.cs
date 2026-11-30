using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using LBank.Net.Objects.Internal;
using Microsoft.Extensions.Logging;

namespace LBank.Net.Objects.Sockets.Subscriptions
{
    /// <summary>
    /// Consumes V3 unsubscribe confirmations that no unsubscribe query waits for: an unsubscribe query completes on the
    /// first confirmation of its pairs, and the server sends one per pair.
    /// </summary>
    internal class LBankV3UnsubscribeConfirmationSubscription : SystemSubscription
    {
        public LBankV3UnsubscribeConfirmationSubscription(ILogger logger) : base(logger, false)
        {
            MessageRouter = MessageRouter.CreateVoid<LBankV3SocketResponse>("unsub");
        }
    }
}
