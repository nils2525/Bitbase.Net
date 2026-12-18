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

    private async Task<HttpResult<T>> GetAsync<T>(string path, string? symbol, CancellationToken ct) where T : class
    {
        var request = Definitions.GetOrCreate(HttpMethod.Get, BaseAddress, path, BitbaseExchange.RateLimiter);
        var parameters = symbol == null ? null : new Parameters(ParameterSerializationSettings.Default) { { "symbol", symbol } };
        var response = await SendAsync<BitbaseResponse<T>>(request, parameters, ct).ConfigureAwait(false);
        if (response.ResponseHeaders != null)
            BitbaseExchange.HeaderLimit.Update(request, response.ResponseHeaders);
        if (!response.Success)
            return HttpResult.Fail<T>(response);

        var envelope = response.Data;
        var resultCode = envelope.SpotCode ?? envelope.FuturesCode;
        if (resultCode != 0 || envelope.Error != null)
        {
            var code = envelope.Error?.Code ?? envelope.SpotMessage ?? resultCode?.ToString() ?? "missing_code";
            var message = envelope.Error?.Message ?? envelope.FuturesMessage ?? envelope.SpotMessage;
            return HttpResult.Fail<T>(response, new ServerError(code, ErrorInfo.Unknown with { Message = message ?? code }));
        }

        if (envelope.Result == null)
            return HttpResult.Fail<T>(response, new ServerError(BitbaseExchange.MissingResult,
                ErrorInfo.Unknown with { Message = $"Bitbase returned no data for {symbol ?? path}." }));

        return HttpResult.Ok<T>(response, envelope.Result);
    }

    /// <inheritdoc />
    protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(BitbaseExchange.SerializerOptions);

    /// <inheritdoc />
    public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null)
        => BitbaseExchange.FormatSymbol(baseAsset, quoteAsset);

    /// <inheritdoc />
    public Task<HttpResult<BitbaseCurrencies>> GetCurrenciesAsync(CancellationToken ct = default)
        => GetAsync<BitbaseCurrencies>("/sapi/v4/balance/public/currenciesV2", null, ct);

    /// <inheritdoc />
    public Task<HttpResult<BitbaseCurrencyNetworks>> GetCurrencyNetworksAsync(long currencyId, CancellationToken ct = default)
        => GetAsync<BitbaseCurrencyNetworks>($"/sapi/v4/balance/public/currency-v2/{currencyId}", null, ct);

    /// <inheritdoc />
    public Task<HttpResult<BitbaseSpotSymbols>> GetSpotSymbolsAsync(CancellationToken ct = default)
        => GetAsync<BitbaseSpotSymbols>("/sapi/v4/market/public/symbol", null, ct);

    /// <inheritdoc />
    public Task<HttpResult<BitbaseSpotTicker[]>> GetSpotTickersAsync(CancellationToken ct = default)
        => GetAsync<BitbaseSpotTicker[]>("/sapi/v4/market/public/ticker/24h", null, ct);

    /// <inheritdoc />
    public Task<HttpResult<BitbaseBookTicker[]>> GetBookTickersAsync(string? symbol = null, CancellationToken ct = default)
        => GetAsync<BitbaseBookTicker[]>("/sapi/v4/market/public/ticker/book", symbol, ct);

    /// <inheritdoc />
    public Task<HttpResult<BitbaseFuturesSymbol[]>> GetFuturesSymbolsAsync(CancellationToken ct = default)
        => GetAsync<BitbaseFuturesSymbol[]>("/fapi/market/v1/public/symbol/list", null, ct);

    /// <inheritdoc />
    public Task<HttpResult<BitbaseFuturesSnapshot>> GetFuturesTickerAsync(string symbol, CancellationToken ct = default)
        => GetAsync<BitbaseFuturesSnapshot>("/openapi/fapi/trade/v2/public/q/agg-ticker", symbol, ct);
}
