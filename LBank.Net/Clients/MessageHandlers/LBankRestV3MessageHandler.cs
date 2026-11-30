using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using System.IO;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace LBank.Net.Clients.MessageHandlers
{
    internal class LBankRestV3MessageHandler : JsonRestMessageHandler
    {
        private readonly ErrorMapping _errorMapping;

        public override JsonSerializerOptions Options { get; } = LBankExchange._serializerContext;

        public override bool RequiresSeekableStream => true;

        public LBankRestV3MessageHandler(ErrorMapping errorMapping)
        {
            _errorMapping = errorMapping;
        }

        // The documentation lists 200 as success code for market and trading endpoints and 0 for asset endpoints
        private static bool IsSuccessCode(int code) => code == 200 || code == 0;

        public override async ValueTask<Error?> CheckForErrorResponse(RequestDefinition request, HttpResponseHeaders responseHeaders, Stream responseStream)
        {
            var (error, document) = await GetJsonDocument(responseStream).ConfigureAwait(false);
            if (error != null)
                return error;

            if (!document!.RootElement.TryGetProperty("code", out var codeProp) || codeProp.ValueKind != JsonValueKind.Number)
                return null;

            var code = codeProp.GetInt32();
            if (IsSuccessCode(code))
                return null;

            string? msg = document.RootElement.TryGetProperty("message", out var msgProp) ? msgProp.GetString() : null;
            return new ServerError(code.ToString(), _errorMapping.GetErrorInfo(code.ToString(), msg));
        }

        public override async ValueTask<Error> ParseErrorResponse(
            int httpStatusCode,
            HttpResponseHeaders responseHeaders,
            Stream responseStream)
        {
            var (error, document) = await GetJsonDocument(responseStream).ConfigureAwait(false);
            if (error != null)
                return error;

            int? code = document!.RootElement.TryGetProperty("code", out var codeProp) && codeProp.ValueKind == JsonValueKind.Number ? codeProp.GetInt32() : null;
            string? msg = document.RootElement.TryGetProperty("message", out var msgProp) ? msgProp.GetString() : null;
            if (msg == null)
                return new ServerError(ErrorInfo.Unknown);

            if (code == null)
                return new ServerError(new ErrorInfo(ErrorType.Unknown, false, msg));

            return new ServerError(code.Value.ToString(), _errorMapping.GetErrorInfo(code.Value.ToString(), msg));
        }
    }
}
