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
    /// Gets a page of <see href="https://www.bitbase.com/api-document?doc=v2-public-q-funding-rate-record">funding history</see>.
    /// Omit the symbol to discover contracts. Pass the last record ID unchanged to read older records.
    /// </summary>
    Task<HttpResult<BitbaseFundingRatePage>> GetFundingRateHistoryAsync(string? symbol = null, string? id = null, int limit = 200, CancellationToken ct = default);

    /// <summary>
    /// Gets the <see href="https://www.bitbase.com/api-document?doc=v2-public-symbol-detail">configuration of one futures contract</see>.
    /// </summary>
    Task<HttpResult<BitbaseFuturesSymbol>> GetFuturesSymbolAsync(string symbol, CancellationToken ct = default);

    /// <summary>
    /// Gets the <see href="https://www.bitbase.com/api-document?doc=v2-public-q-agg-ticker">perpetual prices</see>.
    /// </summary>
    Task<HttpResult<BitbaseFuturesSnapshot>> GetFuturesTickerAsync(string symbol, CancellationToken ct = default);
}
