using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Internal;

/// <summary>
/// Carries one market data delivery.
/// </summary>
internal sealed class BitbaseUpdate<T>
{
    /// <summary>
    /// [<c>event</c>] Identifies the subscription.
    /// </summary>
    [JsonPropertyName("event")]
    public string Event { get; init; } = default!;

    /// <summary>
    /// [<c>topic</c>] Identifies the channel.
    /// </summary>
    [JsonPropertyName("topic")]
    public string Topic { get; init; } = default!;

    /// <summary>
    /// [<c>data</c>] Contains the market payload.
    /// </summary>
    [JsonPropertyName("data")]
    public required T Data { get; init; } = default!;
}
