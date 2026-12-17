using Bitbase.Net.Interfaces.Clients;
using Bitbase.Net.Objects.Options;
using CryptoExchange.Net.Clients;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Bitbase.Net.Clients;

/// <inheritdoc />
internal sealed class BitbaseUserClientProvider(HttpClient http, ILoggerFactory logger, IOptions<BitbaseRestOptions> rest, IOptions<BitbaseSocketOptions> socket)
    : UserClientProvider<IBitbaseRestClient, IBitbaseSocketClient, BitbaseRestOptions, BitbaseSocketOptions, BitbaseCredentials, BitbaseEnvironment>(
        http, logger, rest, socket), IBitbaseUserClientProvider
{
    /// <inheritdoc />
    public override string ExchangeName => BitbaseExchange.ExchangeName;

    /// <inheritdoc />
    protected override IBitbaseRestClient ConstructRestClient(HttpClient client, ILoggerFactory? loggerFactory, IOptions<BitbaseRestOptions> options)
        => new BitbaseRestClient(client, loggerFactory, options);

    /// <inheritdoc />
    protected override IBitbaseSocketClient ConstructSocketClient(ILoggerFactory? loggerFactory, IOptions<BitbaseSocketOptions> options)
        => new BitbaseSocketClient(options, loggerFactory);
}
