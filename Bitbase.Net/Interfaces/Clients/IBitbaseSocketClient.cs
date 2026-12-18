using CryptoExchange.Net.Interfaces.Clients;

namespace Bitbase.Net.Interfaces.Clients;

/// <summary>
/// Provides the public Bitbase streams.
/// </summary>
public interface IBitbaseSocketClient : ISocketClient<BitbaseCredentials>
{
    /// <summary>
    /// Provides futures data.
    /// </summary>
    IBitbaseFuturesSocketApi FuturesApi { get; }
}
