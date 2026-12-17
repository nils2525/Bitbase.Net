using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Models;

/// <summary>
/// Identifies a currency contract on a Bitbase network.
/// </summary>
public sealed class BitbaseChain
{
    /// <summary>
    /// [<c>chainId</c>] Identifies the network within Bitbase.
    /// </summary>
    [JsonPropertyName("chainId")]
    public long ChainId { get; init; }

    /// <summary>
    /// [<c>contract</c>] Gives the token address when applicable.
    /// </summary>
    [JsonPropertyName("contract")]
    public string? Contract { get; init; }
}
