using CryptoExchange.Net.Interfaces.Clients;

namespace Bitbase.Net.Interfaces.Clients;

/// <summary>
/// Provides the public Bitbase streams.
/// </summary>
public interface IBitbaseSocketClient : ISocketClient<BitbaseCredentials>
{
    /// <summary>
    /// Provides spot data.
    /// </summary>
    IBitbaseSpotSocketApi SpotApi { get; }

    /// <summary>
    /// Provides futures data.
    /// </summary>
    IBitbaseFuturesSocketApi FuturesApi { get; }
}
