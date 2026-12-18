using Bitbase.Net.Objects.Options;
using Bitbase.Net.Objects.Sockets;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Objects.Options;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Logging;
using System.Net.WebSockets;

namespace Bitbase.Net.Clients;

/// <summary>
/// Provides the public socket protocol shared by the spot and futures gateways.
/// </summary>
internal abstract class BitbaseSocketApi : SocketApiClient<BitbaseEnvironment, BitbaseCredentials>
{
    private readonly string _userAgent;

    /// <summary>
    /// Starts heartbeat supervision for every connection.
    /// </summary>
    protected BitbaseSocketApi(BitbaseSocketClient baseClient, ILoggerFactory? logger, string address, BitbaseSocketOptions options, SocketApiOptions apiOptions)
        : base(logger, BitbaseExchange.ExchangeName, address, options, apiOptions)
    {
        _userAgent = BitbaseExchange.GetUserAgent(baseClient);
        MaxIndividualSubscriptionsPerConnection = 90;
        RegisterPeriodicQuery("Ping", TimeSpan.FromSeconds(10), static _ => new BitbasePingQuery(),
            static (connection, result) =>
            {
                if (result.Error?.ErrorType == ErrorType.Timeout)
                    _ = connection.TriggerReconnectAsync();
            });
    }

    /// <inheritdoc />
    protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(BitbaseExchange.SerializerOptions);

    /// <inheritdoc />
    protected override WebSocketParameters GetWebSocketParameters(string address)
    {
        var parameters = base.GetWebSocketParameters(address);
        parameters.Headers["User-Agent"] = _userAgent;
        return parameters;
    }

    /// <summary>
    /// Subscribes without a symbol filter to a native bulk stream.
    /// </summary>
    protected Task<WebSocketResult<UpdateSubscription>> SubscribeAllAsync<T>(string channel, Action<DataEvent<T>> handler, CancellationToken ct)
        => SubscribeAsync(BaseAddress, new BitbaseSubscription<T>(_logger, channel, null, "", handler, null, null), ct);

    /// <summary>
    /// Subscribes to one batch and routes each update by its native symbol.
    /// </summary>
    protected Task<WebSocketResult<UpdateSubscription>> SubscribeBatchAsync<T>(string channel, IReadOnlyList<string> symbols,
        int maximum, Action<DataEvent<T>> handler, Func<T, string> symbol, Func<T, DateTime>? timestamp, CancellationToken ct, string suffix = "")
    {
        if (symbols.Count < 1 || symbols.Count > maximum)
            throw new ArgumentOutOfRangeException(nameof(symbols), $"Expected between 1 and {maximum} symbols.");

        var markets = symbols.Select(s => s.ToLowerInvariant()).ToArray();
        return SubscribeAsync(BaseAddress, new BitbaseSubscription<T>(_logger, channel, markets, suffix, handler, symbol, timestamp), ct);
    }

    /// <inheritdoc />
    public override ISocketMessageHandler CreateMessageConverter(WebSocketMessageType messageType) => new BitbaseSocketMessageHandler();

    /// <inheritdoc />
    public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null)
        => BitbaseExchange.FormatSymbol(baseAsset, quoteAsset);
}
