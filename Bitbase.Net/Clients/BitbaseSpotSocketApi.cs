using Bitbase.Net.Interfaces.Clients;
using Bitbase.Net.Objects.Models;
using Bitbase.Net.Objects.Options;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using Microsoft.Extensions.Logging;

namespace Bitbase.Net.Clients;

/// <inheritdoc />
internal sealed class BitbaseSpotSocketApi(BitbaseSocketClient baseClient, ILoggerFactory? logger, BitbaseSocketOptions options)
    : BitbaseSocketApi(baseClient, logger, options.Environment.SpotAddress, options, options.SpotOptions), IBitbaseSpotSocketApi
{
    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(Action<DataEvent<BitbaseSpotTicker[]>> handler, CancellationToken ct = default)
        => SubscribeAllAsync("tickers", handler, ct);

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToDepthUpdatesAsync(IReadOnlyList<string> symbols, Action<DataEvent<BitbaseSpotDepth>> handler, CancellationToken ct = default)
        => SubscribeBatchAsync("depth", symbols, BitbaseExchange.SpotBatchSize, handler,
            static data => data.Symbol, null, ct, ",5");

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(IReadOnlyList<string> symbols, Action<DataEvent<BitbaseSpotTrade>> handler, CancellationToken ct = default)
        => SubscribeBatchAsync("trade", symbols, BitbaseExchange.SpotBatchSize, handler,
            static data => data.Symbol, static data => data.Timestamp, ct);
}
