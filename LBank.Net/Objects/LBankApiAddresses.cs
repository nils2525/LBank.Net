namespace LBank.Net.Objects
{
    /// <summary>
    /// Api addresses
    /// </summary>
    public class LBankApiAddresses
    {
        /// <summary>
        /// The address used by the LBankRestClient for the Spot API
        /// </summary>
        public string RestClientSpotAddress { get; set; } = "";
        /// <summary>
        /// The address used by the LBankRestClient for the V3 API
        /// </summary>
        public string RestClientV3ApiAddress { get; set; } = "";
        /// <summary>
        /// The address used by the LBankSocketClient for the websocket API
        /// </summary>
        public string SocketClientSpotAddress { get; set; } = "";
        /// <summary>
        /// The address used by the LBankSocketClient for the undocumented legacy V3 websocket of the Spot API
        /// </summary>
        public string SocketClientV3SpotAddress { get; set; } = "";
        /// <summary>
        /// The address used by the LBankSocketClient for the public websocket of the V3 API
        /// </summary>
        public string SocketClientV3ApiAddress { get; set; } = "";

        /// <summary>
        /// The default addresses to connect to the LBank API
        /// </summary>
        public static LBankApiAddresses Default = new LBankApiAddresses
        {
            RestClientSpotAddress = "https://api.lbank.info",
            RestClientV3ApiAddress = "https://openapi.lbank.com",
            SocketClientSpotAddress = "wss://www.lbkex.net",
            SocketClientV3SpotAddress = "wss://www.lbank.com",
            SocketClientV3ApiAddress = "wss://openapi.lbank.com/wss/openapi/public"
        };
    }
}
