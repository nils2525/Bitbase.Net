using Bitbase.Net.Objects.Models;
using CryptoExchange.Net.Interfaces.Clients;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;

namespace Bitbase.Net.Interfaces.Clients;

/// <summary>
/// Streams public futures data.
/// </summary>
public interface IBitbaseFuturesSocketApi : ISocketApiClient
{
    /// <summary>
    /// Requests the <see href="https://www.bitbase.com/futures/trade/btc_usdt">agg_tickers</see> broadcast with the documented <see href="https://www.bitbase.com/api-document?doc=v2-ws-public-agg-ticker">aggregate fields</see>.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToAggregateUpdatesAsync(Action<DataEvent<BitbaseFuturesAggregate[]>> handler, CancellationToken ct = default);

    /// <summary>
    /// Requests the <see href="https://www.bitbase.com/futures/trade/btc_usdt">tickers</see> broadcast with the documented <see href="https://www.bitbase.com/api-document?doc=v2-ws-public-ticker">turnover fields</see>.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(Action<DataEvent<BitbaseFuturesTicker[]>> handler, CancellationToken ct = default);

    /// <summary>
    /// Subscribes to individual futures matches. See <see href="https://www.bitbase.com/api-document?doc=v2-ws-public-trade">trade</see>.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(IReadOnlyList<string> symbols, Action<DataEvent<BitbaseFuturesTrade>> handler, CancellationToken ct = default);
}
