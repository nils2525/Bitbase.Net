using Bitbase.Net.Objects.Models;
using CryptoExchange.Net.Interfaces.Clients;
using CryptoExchange.Net.Objects;

namespace Bitbase.Net.Interfaces.Clients;

/// <summary>
/// Queries Bitbase public market data without an API key.
/// </summary>
public interface IBitbaseRestApi : IRestApiClient
{
    /// <summary>
    /// Gets the <see href="https://www.bitbase.com/sapi/v4/balance/public/currenciesV2">currency catalog</see>.
    /// </summary>
    Task<HttpResult<BitbaseCurrencies>> GetCurrenciesAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets the <see href="https://www.bitbase.com/sapi/v4/balance/public/currency-v2/2">public transfer networks</see> for a catalog currency ID.
    /// </summary>
    Task<HttpResult<BitbaseCurrencyNetworks>> GetCurrencyNetworksAsync(long currencyId, CancellationToken ct = default);

    /// <summary>
    /// Gets the <see href="https://www.bitbase.com/sapi/v4/market/public/symbol">spot market catalog</see>.
    /// </summary>
    Task<HttpResult<BitbaseSpotSymbols>> GetSpotSymbolsAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets the <see href="https://www.bitbase.com/sapi/v4/market/public/ticker/24h">rolling spot statistics</see>.
    /// </summary>
    Task<HttpResult<BitbaseSpotTicker[]>> GetSpotTickersAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets the <see href="https://www.bitbase.com/sapi/v4/market/public/ticker/book">spot quotes</see>.
    /// </summary>
    Task<HttpResult<BitbaseBookTicker[]>> GetBookTickersAsync(string? symbol = null, CancellationToken ct = default);

    /// <summary>
    /// Gets the <see href="https://www.bitbase.com/api-document?doc=v2-public-symbol-detail">futures catalog</see> from the <see href="https://www.bitbase.com/fapi/market/v1/public/symbol/list">bulk list</see>.
    /// </summary>
    Task<HttpResult<BitbaseFuturesSymbol[]>> GetFuturesSymbolsAsync(CancellationToken ct = default);

    /// <summary>
    /// Gets the <see href="https://www.bitbase.com/api-document?doc=v2-public-q-agg-ticker">perpetual prices</see>.
    /// </summary>
    Task<HttpResult<BitbaseFuturesSnapshot>> GetFuturesTickerAsync(string symbol, CancellationToken ct = default);
}
