using Bitbase.Net.Interfaces.Clients;
using Bitbase.Net.Objects.Options;
using CryptoExchange.Net.Clients;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Bitbase.Net.Clients;

/// <inheritdoc />
public sealed class BitbaseSocketClient : BaseSocketClient<BitbaseEnvironment, BitbaseCredentials>, IBitbaseSocketClient
{
    /// <inheritdoc />
    public IBitbaseSpotSocketApi SpotApi { get; }

    /// <inheritdoc />
    public IBitbaseFuturesSocketApi FuturesApi { get; }

    /// <summary>
    /// Creates a client with optional configuration.
    /// </summary>
    public BitbaseSocketClient(Action<BitbaseSocketOptions>? configure = null)
        : this(Options.Create(ApplyOptionsDelegate(configure)), null)
    { }

    /// <summary>
    /// Creates a client using injected transport settings.
    /// </summary>
    public BitbaseSocketClient(IOptions<BitbaseSocketOptions> options, ILoggerFactory? logger)
        : base(logger, BitbaseExchange.ExchangeName)
    {
        Initialize(options.Value);
        SpotApi = AddApiClient(new BitbaseSpotSocketApi(this, logger, options.Value));
        FuturesApi = AddApiClient(new BitbaseFuturesSocketApi(this, logger, options.Value));
    }
}
