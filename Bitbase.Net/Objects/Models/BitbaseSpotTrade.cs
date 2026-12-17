using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Models;

/// <summary>
/// Reports one matched spot trade.
/// </summary>
public sealed class BitbaseSpotTrade
{
    /// <summary>
    /// [<c>s</c>] Identifies the native market.
    /// </summary>
    [JsonPropertyName("s")]
    public required string Symbol { get; init; } = default!;

    /// <summary>
    /// [<c>t</c>] Gives execution time in UTC.
    /// </summary>
    [JsonPropertyName("t")]
    public required DateTime Timestamp { get; init; }

    /// <summary>
    /// [<c>i</c>] Identifies the trade.
    /// </summary>
    [JsonPropertyName("i")]
    public string Id { get; init; } = default!;

    /// <summary>
    /// [<c>p</c>] Gives the execution price.
    /// </summary>
    [JsonPropertyName("p")]
    public required decimal Price { get; init; }

    /// <summary>
    /// [<c>q</c>] Gives the base amount.
    /// </summary>
    [JsonPropertyName("q")]
    public required decimal Quantity { get; init; }

    /// <summary>
    /// [<c>b</c>] Indicates that the seller took liquidity.
    /// </summary>
    [JsonPropertyName("b")]
    public required bool BuyerIsMaker { get; init; }
}
