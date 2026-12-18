using Bitbase.Net.Interfaces.Clients;
using Bitbase.Net.Objects.Options;
using CryptoExchange.Net.Clients;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Bitbase.Net.Clients;

/// <inheritdoc />
public sealed class BitbaseRestClient : BaseRestClient<BitbaseEnvironment, BitbaseCredentials>, IBitbaseRestClient
{
    /// <inheritdoc />
    public IBitbaseRestApi MarketApi { get; }

    /// <summary>
    /// Creates a client with optional configuration.
    /// </summary>
    public BitbaseRestClient(Action<BitbaseRestOptions>? configure = null)
        : this(null, null, Options.Create(ApplyOptionsDelegate(configure)))
    { }

    /// <summary>
    /// Creates a client using injected transport settings.
    /// </summary>
    public BitbaseRestClient(HttpClient? http, ILoggerFactory? logger, IOptions<BitbaseRestOptions> options)
        : base(logger, BitbaseExchange.ExchangeName)
    {
        Initialize(options.Value);
        MarketApi = AddApiClient(new BitbaseRestApi(this, logger, http, options.Value));
    }
}
