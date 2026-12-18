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
    /// Subscribes to <see href="https://www.bitbase.com/api-document?doc=v2-ws-public-agg-ticker">aggregate quotes</see> for the specified contracts.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToAggregateUpdatesAsync(IReadOnlyList<string> symbols, Action<DataEvent<BitbaseFuturesAggregate>> handler, CancellationToken ct = default);

    /// <summary>
    /// Subscribes to individual futures matches. See <see href="https://www.bitbase.com/api-document?doc=v2-ws-public-trade">trade</see>.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(IReadOnlyList<string> symbols, Action<DataEvent<BitbaseFuturesTrade>> handler, CancellationToken ct = default);
}
