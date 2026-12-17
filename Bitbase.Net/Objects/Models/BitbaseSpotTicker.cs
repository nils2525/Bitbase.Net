using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Models;

/// <summary>
/// Reports spot prices and rolling volumes.
/// </summary>
public sealed class BitbaseSpotTicker
{
    /// <summary>
    /// [<c>s</c>] Identifies the native market.
    /// </summary>
    [JsonPropertyName("s")]
    public string Symbol { get; init; } = default!;

    /// <summary>
    /// [<c>t</c>] Gives the source time in UTC.
    /// </summary>
    [JsonPropertyName("t")]
    public DateTime Timestamp { get; init; }

    /// <summary>
    /// [<c>o</c>] Gives the opening price of the rolling day.
    /// </summary>
    [JsonPropertyName("o")]
    public decimal? OpenPrice { get; init; }

    /// <summary>
    /// [<c>c</c>] Gives the latest matched price.
    /// </summary>
    [JsonPropertyName("c")]
    public decimal? LastPrice { get; init; }

    /// <summary>
    /// [<c>h</c>] Gives the highest price of the rolling day.
    /// </summary>
    [JsonPropertyName("h")]
    public decimal? HighPrice { get; init; }

    /// <summary>
    /// [<c>l</c>] Gives the lowest price of the rolling day.
    /// </summary>
    [JsonPropertyName("l")]
    public decimal? LowPrice { get; init; }

    /// <summary>
    /// [<c>cv</c>] Gives the price change in quote units.
    /// </summary>
    [JsonPropertyName("cv")]
    public decimal? Change { get; init; }

    /// <summary>
    /// [<c>cr</c>] Gives the fractional price change.
    /// </summary>
    [JsonPropertyName("cr")]
    public decimal? ChangeRatio { get; init; }

    /// <summary>
    /// [<c>q</c>] Gives the rolling volume in base units.
    /// </summary>
    [JsonPropertyName("q")]
    public decimal? Volume { get; init; }

    /// <summary>
    /// [<c>v</c>] Gives the rolling volume in quote units.
    /// </summary>
    [JsonPropertyName("v")]
    public decimal? QuoteVolume { get; init; }
}
