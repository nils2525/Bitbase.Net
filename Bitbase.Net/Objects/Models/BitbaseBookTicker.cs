using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Models;

/// <summary>
/// Reports the best currently quoted spot prices and sizes.
/// </summary>
public sealed class BitbaseBookTicker
{
    /// <summary>
    /// [<c>s</c>] Identifies the native market.
    /// </summary>
    [JsonPropertyName("s")]
    public string Symbol { get; init; } = default!;

    /// <summary>
    /// [<c>t</c>] Gives the quote time in UTC.
    /// </summary>
    [JsonPropertyName("t")]
    public DateTime Timestamp { get; init; }

    /// <summary>
    /// [<c>bp</c>] Gives the highest bid.
    /// </summary>
    [JsonPropertyName("bp")]
    public decimal? BestBid { get; init; }

    /// <summary>
    /// [<c>bq</c>] Gives its base quantity.
    /// </summary>
    [JsonPropertyName("bq")]
    public decimal? BidQuantity { get; init; }

    /// <summary>
    /// [<c>ap</c>] Gives the lowest ask.
    /// </summary>
    [JsonPropertyName("ap")]
    public decimal? BestAsk { get; init; }

    /// <summary>
    /// [<c>aq</c>] Gives its base quantity.
    /// </summary>
    [JsonPropertyName("aq")]
    public decimal? AskQuantity { get; init; }
}
