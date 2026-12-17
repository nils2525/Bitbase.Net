using Bitbase.Net.Objects.Models;
using CryptoExchange.Net.Interfaces.Clients;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;

namespace Bitbase.Net.Interfaces.Clients;

/// <summary>
/// Streams public spot data.
/// </summary>
public interface IBitbaseSpotSocketApi : ISocketApiClient
{
    /// <summary>
    /// Requests all spot tickers from the public trading page. See <see href="https://www.bitbase.com/trade/btc_usdt">tickers</see>.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(Action<DataEvent<BitbaseSpotTicker[]>> handler, CancellationToken ct = default);

    /// <summary>
    /// Requests five levels per side as replacement snapshots. See <see href="https://www.bitbase.com/trade/btc_usdt">depth</see>.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToDepthUpdatesAsync(IReadOnlyList<string> symbols, Action<DataEvent<BitbaseSpotDepth>> handler, CancellationToken ct = default);

    /// <summary>
    /// Subscribes to individual spot matches. See <see href="https://www.bitbase.com/trade/btc_usdt">trade</see>.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(IReadOnlyList<string> symbols, Action<DataEvent<BitbaseSpotTrade>> handler, CancellationToken ct = default);
}
