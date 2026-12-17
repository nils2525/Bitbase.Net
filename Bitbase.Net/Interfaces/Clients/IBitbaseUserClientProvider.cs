using CryptoExchange.Net.Interfaces;

namespace Bitbase.Net.Interfaces.Clients;

/// <summary>
/// Provides separately configured Bitbase clients for each client identity.
/// </summary>
public interface IBitbaseUserClientProvider : IExchangeService
{
    /// <summary>
    /// Gets the REST client for the supplied identity.
    /// </summary>
    IBitbaseRestClient GetRestClient(string userIdentifier, BitbaseCredentials? credentials = null, BitbaseEnvironment? environment = null);

    /// <summary>
    /// Gets the socket client for the supplied identity.
    /// </summary>
    IBitbaseSocketClient GetSocketClient(string userIdentifier, BitbaseCredentials? credentials = null, BitbaseEnvironment? environment = null);

    /// <summary>
    /// Releases the cached clients for this identity.
    /// </summary>
    void ClearUserClients(string userIdentifier);
}
