using Bitbase.Net.Interfaces.Clients;
using Bitbase.Net.Objects.Internal;
using Bitbase.Net.Objects.Models;
using Bitbase.Net.Objects.Options;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Logging;

namespace Bitbase.Net.Clients;

/// <summary>
/// Sends public market requests to the shared REST origin.
/// </summary>
internal sealed class BitbaseRestApi : RestApiClient<BitbaseEnvironment, BitbaseCredentials>, IBitbaseRestApi
{
    private static readonly RequestDefinitionCache Definitions = new();

    /// <inheritdoc />
    protected override IRestMessageHandler MessageHandler { get; } = new BitbaseRestMessageHandler();

    /// <summary>
    /// Initializes a public REST session.
    /// </summary>
    internal BitbaseRestApi(BitbaseRestClient baseClient, ILoggerFactory? logger, HttpClient? http, BitbaseRestOptions options)
        : base(logger, BitbaseExchange.ExchangeName, http, options.Environment.RestAddress, options, options.MarketOptions)
    {
        StandardRequestHeaders["User-Agent"] = BitbaseExchange.GetUserAgent(baseClient);
    }

    private async Task<HttpResult<T>> GetAsync<T>(string path, Parameters parameters, CancellationToken ct) where T : class
    {
        var request = Definitions.GetOrCreate(HttpMethod.Get, BaseAddress, path, BitbaseExchange.RateLimiter);
        var response = await SendAsync<BitbaseResponse<T>>(request, parameters, ct).ConfigureAwait(false);
        if (response.ResponseHeaders != null)
            BitbaseExchange.HeaderLimit.Update(request, response.ResponseHeaders);
        if (!response.Success)
            return HttpResult.Fail<T>(response);

        var envelope = response.Data;
        var resultCode = envelope.FuturesCode;
        if (resultCode != 0 || envelope.Error != null)
        {
            var code = envelope.Error?.Code ?? resultCode?.ToString() ?? "missing_code";
            var message = envelope.Error?.Message ?? envelope.FuturesMessage;
            return HttpResult.Fail<T>(response, new ServerError(code, ErrorInfo.Unknown with { Message = message ?? code }));
        }

        if (envelope.Result == null)
            return HttpResult.Fail<T>(response, new ServerError(BitbaseExchange.MissingResult,
                ErrorInfo.Unknown with { Message = $"Bitbase returned no data for {path}." }));

        return HttpResult.Ok<T>(response, envelope.Result);
    }

    /// <inheritdoc />
    protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(BitbaseExchange.SerializerOptions);

    /// <inheritdoc />
    public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null)
        => BitbaseExchange.FormatSymbol(baseAsset, quoteAsset);

    /// <inheritdoc />
    public Task<HttpResult<BitbaseFundingRatePage>> GetFundingRateHistoryAsync(string? symbol = null, string? id = null, int limit = 200, CancellationToken ct = default)
    {
        if (limit is < 1 or > 200)
            throw new ArgumentOutOfRangeException(nameof(limit));

        var parameters = new Parameters(ParameterSerializationSettings.Default) { { "limit", limit } };
        if (symbol != null)
            parameters.Add("symbol", symbol);
        if (id != null)
        {
            parameters.Add("id", id);
            parameters.Add("direction", "NEXT");
        }

        return GetAsync<BitbaseFundingRatePage>("/openapi/fapi/trade/v2/public/q/funding-rate-record", parameters, ct);
    }

    /// <inheritdoc />
    public Task<HttpResult<BitbaseFuturesSymbol>> GetFuturesSymbolAsync(string symbol, CancellationToken ct = default)
        => GetAsync<BitbaseFuturesSymbol>("/openapi/fapi/trade/v2/public/symbol/detail",
            new Parameters(ParameterSerializationSettings.Default) { { "symbol", symbol } }, ct);

    /// <inheritdoc />
    public Task<HttpResult<BitbaseFuturesSnapshot>> GetFuturesTickerAsync(string symbol, CancellationToken ct = default)
        => GetAsync<BitbaseFuturesSnapshot>("/openapi/fapi/trade/v2/public/q/agg-ticker",
            new Parameters(ParameterSerializationSettings.Default) { { "symbol", symbol } }, ct);
}
