using CryptoExchange.Net.Objects;

namespace Bitbase.Net;

/// <summary>
/// Identifies the REST gateway and the public futures stream.
/// </summary>
public sealed class BitbaseEnvironment(string name, string restAddress, string futuresAddress) : TradeEnvironment(name)
{
    /// <summary>
    /// Uses the production Bitbase OpenAPI and public futures WebSocket.
    /// </summary>
    public static BitbaseEnvironment Live { get; } = new(TradeEnvironmentNames.Live,
        "https://www.bitbase.com", "wss://fstream.bitbase.com/ws/market?type=SYMBOL");

    /// <summary>
    /// Gets the public REST origin.
    /// </summary>
    public string RestAddress { get; } = restAddress;

    /// <summary>
    /// Gets the futures socket URL.
    /// </summary>
    public string FuturesAddress { get; } = futuresAddress;
}
