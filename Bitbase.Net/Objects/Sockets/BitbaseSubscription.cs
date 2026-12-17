using Bitbase.Net.Objects.Internal;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using Microsoft.Extensions.Logging;

namespace Bitbase.Net.Objects.Sockets;

/// <summary>
/// Routes native market events to a single batch or a venue-wide handler.
/// </summary>
internal sealed class BitbaseSubscription<T> : Subscription
{
    private readonly string[] _topics;
    private readonly Action<DataEvent<T>> _handler;
    private readonly Func<T, string>? _symbol;
    private readonly Func<T, DateTime>? _timestamp;

    /// <summary>
    /// Builds matching wire and routing topics, retaining the level count only on the wire.
    /// </summary>
    internal BitbaseSubscription(ILogger logger, string channel, string[]? symbols, string suffix,
        Action<DataEvent<T>> handler, Func<T, string>? symbol, Func<T, DateTime>? timestamp) : base(logger, false)
    {
        _handler = handler;
        _timestamp = timestamp;
        _symbol = symbol;
        _topics = symbols == null ? [channel] : symbols.Select(s => $"{channel}@{s}{suffix}").ToArray();
        IndividualSubscriptionCount = _topics.Length;
        MessageRouter = symbols == null
            ? MessageRouter.CreateForEvent<BitbaseUpdate<T>>(channel, HandleUpdate)
            : MessageRouter.CreateForEvent<BitbaseUpdate<T>>(channel, symbols, HandleUpdate);
    }

    private CallResult HandleUpdate(SocketConnection connection, DateTime received, string? original, BitbaseUpdate<T> update)
    {
        var data = new DataEvent<T>(BitbaseExchange.ExchangeName, update.Data, received, original)
            .WithStreamId(update.Event)
            .WithUpdateType(SocketUpdateType.Update);
        if (_symbol != null)
            data.WithSymbol(_symbol(update.Data));
        if (_timestamp != null)
            data.WithDataTimestamp(_timestamp(update.Data), TimeSpan.Zero);

        _handler(data);
        return CallResult.Ok();
    }

    /// <inheritdoc />
    protected override Query GetSubQuery(SocketConnection connection) => new BitbaseQuery("SUBSCRIBE", _topics);

    /// <inheritdoc />
    protected override Query GetUnsubQuery(SocketConnection connection) => new BitbaseQuery("UNSUBSCRIBE", _topics);
}
