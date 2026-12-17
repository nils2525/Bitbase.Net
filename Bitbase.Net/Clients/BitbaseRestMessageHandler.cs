using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Bitbase.Net.Clients;

/// <summary>
/// Retains native gateway rejections, including HTTP errors outside the normal envelope.
/// </summary>
internal sealed class BitbaseRestMessageHandler : JsonRestMessageHandler
{
    /// <inheritdoc />
    public override JsonSerializerOptions Options => BitbaseExchange.SerializerOptions;

    /// <inheritdoc />
    public override async ValueTask<Error> ParseErrorResponse(int httpStatusCode, HttpResponseHeaders responseHeaders, Stream responseStream)
    {
        var (error, body) = await GetJsonDocument(responseStream).ConfigureAwait(false);
        if (error != null)
            return error;

        using var document = body!;
        var root = document.RootElement;
        if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("error", out var detail) && detail.ValueKind == JsonValueKind.Object)
            root = detail;

        var code = root.ValueKind == JsonValueKind.Object && root.TryGetProperty("code", out var value)
            ? value.ToString() : httpStatusCode.ToString();
        return new ServerError(code, ErrorInfo.Unknown with { Message = root.ToString() });
    }
}
