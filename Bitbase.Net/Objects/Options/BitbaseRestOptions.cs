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

    /// <summary>
    /// Copies the client settings into the target while keeping its market options independent.
    /// </summary>
    internal BitbaseRestOptions Set(BitbaseRestOptions target)
    {
        base.Set(target);
        MarketOptions.Set(target.MarketOptions);
        return target;
    }
}
