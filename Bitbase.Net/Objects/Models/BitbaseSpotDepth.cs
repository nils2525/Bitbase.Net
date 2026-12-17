using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Models;

/// <summary>
/// Contains a replacement spot book at the subscribed depth.
/// </summary>
public sealed class BitbaseSpotDepth
{
    /// <summary>
    /// [<c>s</c>] Identifies the native market.
    /// </summary>
    [JsonPropertyName("s")]
    public string Symbol { get; init; } = default!;

    /// <summary>
    /// [<c>t</c>] Matches the book sequence, not a wall clock.
    /// </summary>
    [JsonPropertyName("t")]
    public long UpdateId { get; init; }

    /// <summary>
    /// [<c>b</c>] Lists price and base quantity in descending bid order.
    /// </summary>
    [JsonPropertyName("b")]
    public decimal[][] Bids { get; init; } = default!;

    /// <summary>
    /// [<c>a</c>] Lists price and base quantity in ascending ask order.
    /// </summary>
    [JsonPropertyName("a")]
    public decimal[][] Asks { get; init; } = default!;
}
