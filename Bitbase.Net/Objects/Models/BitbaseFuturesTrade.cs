using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Models;

/// <summary>
/// Reports one matched futures trade.
/// </summary>
public sealed class BitbaseFuturesTrade
{
    /// <summary>
    /// [<c>s</c>] Identifies the contract.
    /// </summary>
    [JsonPropertyName("s")]
    public required string Symbol { get; init; } = default!;

    /// <summary>
    /// [<c>t</c>] Gives execution time in UTC.
    /// </summary>
    [JsonPropertyName("t")]
    public required DateTime Timestamp { get; init; }

    /// <summary>
    /// [<c>p</c>] Gives the execution price.
    /// </summary>
    [JsonPropertyName("p")]
    public required decimal Price { get; init; }

    /// <summary>
    /// [<c>a</c>] Counts matched contracts.
    /// </summary>
    [JsonPropertyName("a")]
    public required decimal Contracts { get; init; }

    /// <summary>
    /// [<c>m</c>] Identifies the aggressor as BID or ASK.
    /// </summary>
    [JsonPropertyName("m")]
    public required string TakerSide { get; init; } = default!;
}
