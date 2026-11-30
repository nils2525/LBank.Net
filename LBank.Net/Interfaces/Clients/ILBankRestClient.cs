using CryptoExchange.Net.Interfaces.Clients;
using LBank.Net.Interfaces.Clients.SpotApi;
using LBank.Net.Interfaces.Clients.V3Api;

namespace LBank.Net.Interfaces.Clients
{
    /// <summary>
    /// Client for accessing the LBank Rest API. 
    /// </summary>
    public interface ILBankRestClient : IRestClient<LBankCredentials>
    {
        /// <summary>
        /// Spot API endpoints
        /// </summary>
        /// <see cref="ILBankRestClientSpotApi"/>
        public ILBankRestClientSpotApi SpotApi { get; }

        /// <summary>
        /// V3 API endpoints for the spot and linear futures markets
        /// </summary>
        /// <see cref="ILBankRestClientV3Api"/>
        public ILBankRestClientV3Api V3Api { get; }
    }
}
