using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Models;

/// <summary>
/// Reports turnover from the tickers stream.
/// </summary>
public sealed class BitbaseFuturesTicker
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
    /// [<c>r</c>] Gives the fractional change over the rolling day.
    /// </summary>
    [JsonPropertyName("r")]
    public decimal? ChangeRatio { get; init; }

    /// <summary>
    /// [<c>a</c>] Counts contracts traded in the rolling day.
    /// </summary>
    [JsonPropertyName("a")]
    public decimal? VolumeContracts { get; init; }

    /// <summary>
    /// [<c>v</c>] Gives turnover in quote units.
    /// </summary>
    [JsonPropertyName("v")]
    public decimal? QuoteVolume { get; init; }
}
