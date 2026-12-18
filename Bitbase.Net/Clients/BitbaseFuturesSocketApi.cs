using Bitbase.Net.Interfaces.Clients;
using Bitbase.Net.Objects.Models;
using Bitbase.Net.Objects.Options;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using Microsoft.Extensions.Logging;

namespace Bitbase.Net.Clients;

/// <inheritdoc />
internal sealed class BitbaseFuturesSocketApi(BitbaseSocketClient baseClient, ILoggerFactory? logger, BitbaseSocketOptions options)
    : BitbaseSocketApi(baseClient, logger, options.Environment.FuturesAddress, options, options.FuturesOptions), IBitbaseFuturesSocketApi
{
    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToAggregateUpdatesAsync(Action<DataEvent<BitbaseFuturesAggregate[]>> handler, CancellationToken ct = default)
        => SubscribeAllAsync("agg_tickers", handler, ct);

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(Action<DataEvent<BitbaseFuturesTicker[]>> handler, CancellationToken ct = default)
        => SubscribeAllAsync("tickers", handler, ct);

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(IReadOnlyList<string> symbols, Action<DataEvent<BitbaseFuturesTrade>> handler, CancellationToken ct = default)
        => SubscribeBatchAsync("trade", symbols, BitbaseExchange.FuturesBatchSize, handler,
            static data => data.Symbol, static data => data.Timestamp, ct);
}
