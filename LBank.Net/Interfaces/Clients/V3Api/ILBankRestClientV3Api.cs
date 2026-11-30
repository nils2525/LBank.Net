using CryptoExchange.Net.Interfaces.Clients;
using System;

namespace LBank.Net.Interfaces.Clients.V3Api
{
    /// <summary>
    /// LBank V3 API endpoints, serving the spot and linear futures markets through the <see cref="Enums.Category"/> parameter.
    /// Only public market data endpoints are implemented.
    /// </summary>
    public interface ILBankRestClientV3Api : IRestApiClient<LBankCredentials>, IDisposable
    {
        /// <summary>
        /// Endpoints related to retrieving market and system data
        /// </summary>
        /// <see cref="ILBankRestClientV3ApiExchangeData" />
        public ILBankRestClientV3ApiExchangeData ExchangeData { get; }
    }
}
