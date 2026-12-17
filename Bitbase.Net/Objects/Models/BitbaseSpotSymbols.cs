using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Models;

/// <summary>
/// Contains the public spot market catalog.
/// </summary>
public sealed class BitbaseSpotSymbols
{
    /// <summary>
    /// [<c>time</c>] Gives the catalog time in UTC.
    /// </summary>
    [JsonPropertyName("time")]
    public DateTime Timestamp { get; init; }

    /// <summary>
    /// [<c>version</c>] Identifies this revision.
    /// </summary>
    [JsonPropertyName("version")]
    public string Version { get; init; } = default!;

    /// <summary>
    /// [<c>symbols</c>] Lists the markets.
    /// </summary>
    [JsonPropertyName("symbols")]
    public BitbaseSpotSymbol[] Symbols { get; init; } = default!;
}
