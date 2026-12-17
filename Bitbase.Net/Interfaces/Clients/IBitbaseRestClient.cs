using CryptoExchange.Net.Interfaces.Clients;

namespace Bitbase.Net.Interfaces.Clients;

/// <summary>
/// Provides the public Bitbase REST endpoints.
/// </summary>
public interface IBitbaseRestClient : IRestClient<BitbaseCredentials>
{
    /// <summary>
    /// Provides market data.
    /// </summary>
    IBitbaseRestApi MarketApi { get; }
}
