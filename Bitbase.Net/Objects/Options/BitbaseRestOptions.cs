using CryptoExchange.Net.Objects.Options;

namespace Bitbase.Net.Objects.Options;

/// <summary>
/// Configures public queries to the Bitbase gateway.
/// </summary>
public sealed class BitbaseRestOptions : RestExchangeOptions<BitbaseEnvironment, BitbaseCredentials>
{
    /// <summary>
    /// Configures the market data API.
    /// </summary>
    public RestApiOptions MarketOptions { get; } = new();

    /// <summary>
    /// Uses the live gateway by default.
    /// </summary>
    public BitbaseRestOptions() => Environment = BitbaseEnvironment.Live;
}
