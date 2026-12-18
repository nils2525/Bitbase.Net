using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Models;

/// <summary>
/// Contains a page of visible funding records. A short page may still have a successor.
/// </summary>
public sealed class BitbaseFundingRatePage
{
    /// <summary>
    /// [<c>hasPrev</c>] Indicates whether newer records are available.
    /// </summary>
    [JsonPropertyName("hasPrev")]
    public bool? HasPrevious { get; init; }

    /// <summary>
    /// [<c>hasNext</c>] Indicates whether older records are available.
    /// </summary>
    [JsonPropertyName("hasNext")]
    public bool? HasNext { get; init; }

    /// <summary>
    /// [<c>items</c>] Contains the records in descending ID order.
    /// </summary>
    [JsonPropertyName("items")]
    public required BitbaseFundingRate[] Items { get; init; }
}
