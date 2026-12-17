using CryptoExchange.Net.Objects;

namespace Bitbase.Net;

/// <summary>
/// Identifies the REST gateway and the separate spot and perpetual streams.
/// </summary>
public sealed class BitbaseEnvironment(string name, string restAddress, string spotAddress, string futuresAddress) : TradeEnvironment(name)
{
    /// <summary>
    /// Uses the public Bitbase trading site and streaming services.
    /// </summary>
    public static BitbaseEnvironment Live { get; } = new(TradeEnvironmentNames.Live,
        "https://www.bitbase.com", "wss://stream.bitbase.com/public", "wss://fstream.bitbase.com/ws/market?type=SYMBOL");

    /// <summary>
    /// Gets the public REST origin.
    /// </summary>
    public string RestAddress { get; } = restAddress;

    /// <summary>
    /// Gets the spot socket URL.
    /// </summary>
    public string SpotAddress { get; } = spotAddress;

    /// <summary>
    /// Gets the futures socket URL.
    /// </summary>
    public string FuturesAddress { get; } = futuresAddress;
}
