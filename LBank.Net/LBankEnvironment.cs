using CryptoExchange.Net.Objects;
using LBank.Net.Objects;

namespace LBank.Net
{
    /// <summary>
    /// LBank environments
    /// </summary>
    public class LBankEnvironment : TradeEnvironment
    {
        /// <summary>
        /// Rest Spot API address
        /// </summary>
        public string RestClientSpotAddress { get; }

        /// <summary>
        /// Rest V3 API address
        /// </summary>
        public string RestClientV3ApiAddress { get; }

        /// <summary>
        /// Socket API address
        /// </summary>
        public string SocketClientAddress { get; }

        /// <summary>
        /// Socket address of the undocumented legacy V3 websocket of the Spot API
        /// </summary>
        public string SocketClientV3Address { get; }

        /// <summary>
        /// Public socket address of the V3 API
        /// </summary>
        public string SocketClientV3ApiAddress { get; }

        internal LBankEnvironment(
            string name,
            string restSpotAddress,
            string restV3ApiAddress,
            string streamAddress,
            string streamV3Address,
            string streamV3ApiAddress) :
            base(name)
        {
            RestClientSpotAddress = restSpotAddress;
            RestClientV3ApiAddress = restV3ApiAddress;
            SocketClientAddress = streamAddress;
            SocketClientV3Address = streamV3Address;
            SocketClientV3ApiAddress = streamV3ApiAddress;
        }

        /// <summary>
        /// ctor for DI, use <see cref="CreateCustom(string, string, string, string, string, string)"/> for creating a custom environment
        /// </summary>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public LBankEnvironment() : base(TradeEnvironmentNames.Live)
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        { }

        /// <summary>
        /// Get the LBank environment by name
        /// </summary>
        public static LBankEnvironment? GetEnvironmentByName(string? name)
         => name switch
         {
             TradeEnvironmentNames.Live => Live,
             "" => Live,
             null => Live,
             _ => default
         };

        /// <summary>
        /// Available environment names
        /// </summary>
        /// <returns></returns>
        public static string[] All => [Live.Name];

        /// <summary>
        /// Live environment
        /// </summary>
        public static LBankEnvironment Live { get; }
            = new LBankEnvironment(TradeEnvironmentNames.Live,
                                     LBankApiAddresses.Default.RestClientSpotAddress,
                                     LBankApiAddresses.Default.RestClientV3ApiAddress,
                                     LBankApiAddresses.Default.SocketClientSpotAddress,
                                     LBankApiAddresses.Default.SocketClientV3SpotAddress,
                                     LBankApiAddresses.Default.SocketClientV3ApiAddress);

        /// <summary>
        /// Create a custom environment
        /// </summary>
        public static LBankEnvironment CreateCustom(
                        string name,
                        string spotRestAddress,
                        string spotSocketStreamsAddress,
                        string spotSocketStreamsV3Address)
            => new LBankEnvironment(name, spotRestAddress, LBankApiAddresses.Default.RestClientV3ApiAddress, spotSocketStreamsAddress, spotSocketStreamsV3Address, LBankApiAddresses.Default.SocketClientV3ApiAddress);

        /// <summary>
        /// Create a custom environment including the V3 API addresses
        /// </summary>
        public static LBankEnvironment CreateCustom(
                        string name,
                        string spotRestAddress,
                        string v3ApiRestAddress,
                        string spotSocketStreamsAddress,
                        string spotSocketStreamsV3Address,
                        string v3ApiSocketStreamsAddress)
            => new LBankEnvironment(name, spotRestAddress, v3ApiRestAddress, spotSocketStreamsAddress, spotSocketStreamsV3Address, v3ApiSocketStreamsAddress);
    }
}
