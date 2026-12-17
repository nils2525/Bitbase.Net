using CryptoExchange.Net.Objects.Options;

namespace Bitbase.Net.Objects.Options;

/// <summary>
/// Configures Bitbase public streams.
/// </summary>
public sealed class BitbaseSocketOptions : SocketExchangeOptions<BitbaseEnvironment, BitbaseCredentials>
{
    /// <summary>
    /// Configures spot streams.
    /// </summary>
    public SocketApiOptions SpotOptions { get; } = new();

    /// <summary>
    /// Configures futures streams.
    /// </summary>
    public SocketApiOptions FuturesOptions { get; } = new();

    /// <summary>
    /// Uses the live streams with bounded connection sharing.
    /// </summary>
    public BitbaseSocketOptions()
    {
        Environment = BitbaseEnvironment.Live;
        SocketSubscriptionsCombineTarget = 90;
        SocketIndividualSubscriptionCombineTarget = 90;
        MaxConcurrentResubscriptionsPerSocket = 1;
    }

    /// <summary>
    /// Copies the client settings into the target while keeping its spot and futures options independent.
    /// </summary>
    internal BitbaseSocketOptions Set(BitbaseSocketOptions target)
    {
        base.Set(target);
        target.SocketIndividualSubscriptionCombineTarget = SocketIndividualSubscriptionCombineTarget;
        target.ConnectDelayAfterRateLimited = ConnectDelayAfterRateLimited;
        SpotOptions.Set(target.SpotOptions);
        FuturesOptions.Set(target.FuturesOptions);
        return target;
    }
}
