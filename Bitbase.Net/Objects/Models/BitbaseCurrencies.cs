using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Models;

/// <summary>
/// Contains the public currency catalog.
/// </summary>
public sealed class BitbaseCurrencies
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
    /// [<c>currencies</c>] Lists the currencies.
    /// </summary>
    [JsonPropertyName("currencies")]
    public BitbaseCurrency[] Currencies { get; init; } = default!;
}
