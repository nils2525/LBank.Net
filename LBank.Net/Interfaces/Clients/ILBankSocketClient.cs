using CryptoExchange.Net.Interfaces.Clients;
using LBank.Net.Interfaces.Clients.SpotApi;
using LBank.Net.Interfaces.Clients.V3Api;

namespace LBank.Net.Interfaces.Clients
{
    /// <summary>
    /// Client for accessing the LBank websocket API
    /// </summary>
    public interface ILBankSocketClient : ISocketClient<LBankCredentials>
    {
        /// <summary>
        /// Spot API endpoints
        /// </summary>
        /// <see cref="ILBankSocketClientSpotApi"/>
        public ILBankSocketClientSpotApi SpotApi { get; }

        /// <summary>
        /// V3 API public streams for the spot and linear futures markets
        /// </summary>
        /// <see cref="ILBankSocketClientV3Api"/>
        public ILBankSocketClientV3Api V3Api { get; }
    }
}
