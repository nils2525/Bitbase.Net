using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Models;

/// <summary>
/// Represents a public funding record. Unfiltered history can include interim observations.
/// </summary>
public sealed class BitbaseFundingRate
{
    /// <summary>
    /// [<c>id</c>] Gives the exact pagination cursor as decimal text.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    /// [<c>symbol</c>] Identifies the futures contract.
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol { get; init; }

    /// <summary>
    /// [<c>fundingRate</c>] Gives the funding rate as a ratio.
    /// </summary>
    [JsonPropertyName("fundingRate")]
    public required decimal FundingRate { get; init; }

    /// <summary>
    /// [<c>createdTime</c>] Gives the UTC observation time.
    /// </summary>
    [JsonPropertyName("createdTime")]
    public required DateTime CreatedTime { get; init; }

    /// <summary>
    /// [<c>collectionInternal</c>] Gives the collection interval in seconds.
    /// </summary>
    [JsonPropertyName("collectionInternal")]
    public required int CollectionInterval { get; init; }
}
